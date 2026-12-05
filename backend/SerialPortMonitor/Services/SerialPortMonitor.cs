using System.IO.Ports;
using System.Threading.Channels;
using backend.SerialPortMonitor.Configuration;
using backend.SerialPortMonitor.Domain;

namespace backend.SerialPortMonitor.Services;

public sealed partial class SerialPortMonitor : IDataProvider<byte, byte[]>
{
    private const long DroppedLogInterval = 1024;

    private readonly SerialPort _serialPort;
    private readonly Channel<byte> _messageChannel;
    private readonly ILogger<SerialPortMonitor> _logger;
    private readonly int _readBufferSize;
    private readonly Lock _lifecycleLock = new();
    private readonly Lock _writeLock = new();

    private CancellationTokenSource? _readCts;
    private Task? _readTask;
    private long _droppedBytesCount;
    private bool _disposed;

    public string PortName { get; }
    public ChannelReader<byte> MessageChannel => _messageChannel.Reader;
    public bool IsOpen => !_disposed && _serialPort.IsOpen;

    public SerialPortMonitor(string portName, SerialPortOptions options, ILogger<SerialPortMonitor> logger)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(portName);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(logger);
        options.Validate();

        PortName = portName.Trim();
        _logger = logger;
        _readBufferSize = options.ReadBufferSize;

        BoundedChannelOptions channelOptions = new(options.ChannelCapacity)
        {
            SingleWriter = true,
            SingleReader = false,
            FullMode = BoundedChannelFullMode.DropOldest
        };
        _messageChannel = Channel.CreateBounded<byte>(channelOptions, OnChannelItemDropped);

        _serialPort = new SerialPort(PortName, options.BaudRate)
        {
            WriteTimeout = options.WriteTimeoutMs
        };
        _serialPort.ErrorReceived += OnErrorReceived;
    }

    public void Open()
    {
        lock (_lifecycleLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_serialPort.IsOpen)
            {
                LogPortIsAlreadyOpen(PortName);
                return;
            }

            _serialPort.Open();
            _readCts = new CancellationTokenSource();
            _readTask = Task.Run(() => ReadLoopAsync(_readCts.Token));
            LogPortOpened(PortName, _serialPort.BaudRate);
        }
    }

    public void Close()
    {
        CancellationTokenSource? cts;
        Task? task;

        lock (_lifecycleLock)
        {
            if (_disposed || !_serialPort.IsOpen)
            {
                return;
            }

            cts = _readCts;
            task = _readTask;
            _readCts = null;
            _readTask = null;

            cts?.Cancel();
            _serialPort.Close();
            LogPortClosed(PortName);
        }

        WaitForReadLoopCleanup(task, cts);
    }

    public void Write(byte[] message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (message.Length == 0)
        {
            return;
        }

        lock (_writeLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (!_serialPort.IsOpen)
            {
                LogWriteOnClosedPort(PortName);
                throw new InvalidOperationException($"Serial port '{PortName}' is not open.");
            }

            _serialPort.Write(message, 0, message.Length);
        }
    }

    public void Dispose()
    {
        CancellationTokenSource? ctsToCancel;
        Task? loopTask;

        lock (_lifecycleLock)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            ctsToCancel = _readCts;
            loopTask = _readTask;
            _readCts = null;
            _readTask = null;

            _serialPort.ErrorReceived -= OnErrorReceived;
            ctsToCancel?.Cancel();

            if (_serialPort.IsOpen)
            {
                _serialPort.Close();
                LogPortClosed(PortName);
            }

            _serialPort.Dispose();
            _messageChannel.Writer.TryComplete();
        }

        WaitForReadLoopCleanup(loopTask, ctsToCancel);
    }

    private async Task ReadLoopAsync(CancellationToken cancellationToken)
    {
        byte[] buffer = new byte[_readBufferSize];
        try
        {
            Stream stream = _serialPort.BaseStream;
            while (!cancellationToken.IsCancellationRequested)
            {
                int bytesRead = await stream
                    .ReadAsync(buffer, cancellationToken)
                    .ConfigureAwait(false);

                if (bytesRead == 0)
                {
                    break;
                }

                for (int i = 0; i < bytesRead; i++)
                {
                    _messageChannel.Writer.TryWrite(buffer[i]);
                }
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or ObjectDisposedException)
        {
            if (!cancellationToken.IsCancellationRequested)
            {
                LogReadLoopFailed(PortName, ex);
                _messageChannel.Writer.TryComplete(ex);
            }
        }
    }

    private static void WaitForReadLoopCleanup(Task? loopTask, CancellationTokenSource? cts)
    {
        try
        {
            loopTask?.Wait(TimeSpan.FromSeconds(1));
        }
        catch (AggregateException)
        {
        }
        finally
        {
            cts?.Dispose();
        }
    }

    private void OnChannelItemDropped(byte _)
    {
        long totalDropped = Interlocked.Increment(ref _droppedBytesCount);
        if (totalDropped == 1 || totalDropped % DroppedLogInterval == 0)
        {
            LogChannelBytesDropped(PortName, totalDropped);
        }
    }

    private void OnErrorReceived(object sender, SerialErrorReceivedEventArgs e)
    {
        LogSerialHardwareError(PortName, e.EventType);
    }

    [LoggerMessage(LogLevel.Information, "Port {PortName} is already open.")]
    partial void LogPortIsAlreadyOpen(string portName);

    [LoggerMessage(LogLevel.Information, "Port {PortName} has been opened at {BaudRate} bps.")]
    partial void LogPortOpened(string portName, int baudRate);

    [LoggerMessage(LogLevel.Information, "Port {PortName} has been closed.")]
    partial void LogPortClosed(string portName);

    [LoggerMessage(LogLevel.Warning, "Attempted to write to closed port {PortName}.")]
    partial void LogWriteOnClosedPort(string portName);

    [LoggerMessage(LogLevel.Warning, "Channel buffer overflow on port {PortName}. Total dropped bytes: {TotalDropped}.")]
    partial void LogChannelBytesDropped(string portName, long totalDropped);

    [LoggerMessage(LogLevel.Warning, "Serial hardware error {ErrorType} on port {PortName}.")]
    partial void LogSerialHardwareError(string portName, SerialError errorType);

    [LoggerMessage(LogLevel.Error, "Read loop terminated unexpectedly on port {PortName}.")]
    partial void LogReadLoopFailed(string portName, Exception exception);
}
