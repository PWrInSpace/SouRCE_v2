using System.IO.Ports;
using System.Threading.Channels;

namespace backend.SerialPortMonitor;

public partial class SerialPortMonitor : IDataProvider<byte, byte[]>
{
    private string PortName { get; }
    private bool _disposed;
    private readonly SerialPort _serialPort;
    private readonly Channel<byte> _messageChannel;
    private readonly ILogger<SerialPortMonitor> _logger;
    private static readonly List<string> Connections = [];

    public ChannelReader<byte> DataReader => _messageChannel.Reader;
    public bool IsOpen => _serialPort.IsOpen;

    public SerialPortMonitor(string portName, ILogger<SerialPortMonitor> logger)
    {
        _logger = logger;
        if (Connections.Contains(portName))
        {
            _logger.LogError("Port {PortName} is already open.", portName);
            throw new ArgumentException($"Port name '{portName}' is already in use");
        }
        Connections.Add(portName);
        PortName = portName;
        //todo ustalić limit dla bounded
        _messageChannel = Channel.CreateUnbounded<byte>();
        _serialPort = new SerialPort(portName);
        _serialPort.DataReceived += DataReceivedHandler;
    }

    public void Open()
    {
        if (!_serialPort.IsOpen)
        {
            _serialPort.Open();
            LogPortOpened(PortName);
        }
        else
        {
            LogPortIsAlreadyOpen(PortName);
        }
    }

    public void Close()
    {
        if (!_serialPort.IsOpen) return;
        _serialPort.Close();
        LogPortClosed(PortName);
    }

    public static string[] GetAvailablePorts()
    {
        return SerialPort.GetPortNames();
    }

    public void Write(byte[] message)
    {
        if (IsOpen)
        {
            _serialPort.Write(message, 0, message.Length);
        }
        else
        {
            _logger.LogWarning("Port {PortName} is not open. Cannot write message.", PortName);
        }
    }

    public void Write(string message)
    {
        if (IsOpen)
        {
            _serialPort.Write(message);
        }
        else
        {
            _logger.LogWarning("Port {PortName} is not open. Cannot write message.", PortName);
        }
    }

    // event will automatically run on separate thread
    private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
    {
        var bytesToRead = _serialPort.BytesToRead;
        if (bytesToRead == 0) return;

        var buffer = new byte[bytesToRead];
        _serialPort.Read(buffer, 0, bytesToRead);

        foreach (var b in buffer)
        {
            _messageChannel.Writer.TryWrite(b);
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed) return;

        if (disposing)
        {
            Close();
            _serialPort.Dispose();
            Connections.Remove(PortName);
            _messageChannel.Writer.TryComplete();
        }

        _disposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    [LoggerMessage(LogLevel.Information, "Port {PortName} is already open.")]
    partial void LogPortIsAlreadyOpen(string portName);

    [LoggerMessage(LogLevel.Information, "Port {PortName} has been opened.")]
    partial void LogPortOpened(string portName);

    [LoggerMessage(LogLevel.Information, "Port {PortName} has been closed.")]
    partial void LogPortClosed(string portName);
}
