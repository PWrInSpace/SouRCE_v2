using System.Buffers;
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
    private Task? _readLoopTask;
    private long _droppedBytesCount;
    private bool _disposed;

    public string PortName { get; }
    public ChannelReader<byte> DataReader => _messageChannel.Reader;
    public bool IsOpen => !_disposed && _serialPort.IsOpen;

    public SerialPortMonitor(
        string portName,
        SerialPortSettings settings,
        ILogger<SerialPortMonitor> logger)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(portName);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(logger);
        settings.Validate();

        PortName = portName.Trim();
        _logger = logger;
        _readBufferSize = settings.ReadBufferSize;

        BoundedChannelOptions channelOptions = new(settings.ChannelCapacity)
        {
            SingleWriter = true,
            SingleReader = false,
            FullMode = BoundedChannelFullMode.DropOldest
        };
        _messageChannel = Channel.CreateBounded<byte>(channelOptions, OnChannelItemDropped);

        _serialPort = new SerialPort(PortName, settings.BaudRate, settings.Parity, settings.DataBits, settings.StopBits)
        {
            Handshake = settings.Handshake,
            DtrEnable = settings.DtrEnable,
            RtsEnable = settings.RtsEnable,
            WriteTimeout = settings.WriteTimeoutMs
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
            _readLoopTask = Task.Run(() => ReadLoopAsync(_readCts.Token));
            LogPortOpened(PortName, _serialPort.BaudRate);
        }
    }

    public void Close()
    {
        CancellationTokenSource? ctsToCancel;
        Task? loopTask;

        lock (_lifecycleLock)
        {
            if (_disposed || !_serialPort.IsOpen)
            {
                return;
            }

            ctsToCancel = _readCts;
            loopTask = _readLoopTask;
            _readCts = null;
            _readLoopTask = null;

            ctsToCancel?.Cancel();
            _serialPort.Close();
            LogPortClosed(PortName);
        }

        WaitForReadLoopCleanup(loopTask, ctsToCancel);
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
            loopTask = _readLoopTask;
            _readCts = null;
            _readLoopTask = null;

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
        byte[] buffer = ArrayPool<byte>.Shared.Rent(_readBufferSize);
        try
        {
            Stream stream = _serialPort.BaseStream;
            while (!cancellationToken.IsCancellationRequested)
            {
                int bytesRead = await stream.ReadAsync(buffer.AsMemory(0, _readBufferSize), cancellationToken)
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
            // Normalne zamknięcie portu
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or ObjectDisposedException)
        {
            if (!cancellationToken.IsCancellationRequested)
            {
                LogReadLoopFailed(PortName, ex);
                _messageChannel.Writer.TryComplete(ex);
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    private void WaitForReadLoopCleanup(Task? loopTask, CancellationTokenSource? cts)
    {
        try
        {
            loopTask?.Wait(TimeSpan.FromSeconds(1));
        }
        catch (AggregateException)
        {
            // Błędy odczytu zostały już zalogowane w ReadLoopAsync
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
