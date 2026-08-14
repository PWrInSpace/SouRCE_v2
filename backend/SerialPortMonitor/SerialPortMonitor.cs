using System.IO.Ports;
using System.Threading.Channels;

namespace backend.SerialPortMonitor;

public class SerialPortMonitor : IDataProvider<byte, byte[]>
{
    private string PortName { get; }
    private bool _disposed;
    private readonly SerialPort _serialPort;
    private readonly Channel<byte> _messageChannel;
    private static readonly List<string> Connections = [];

    public ChannelReader<byte> DataReader => _messageChannel.Reader;
    public bool IsOpen => _serialPort.IsOpen;

    public SerialPortMonitor(string portName)
    {
        if (Connections.Contains(portName))
        {
            throw new ArgumentException($"Port name '{portName}' is already in use");
        }
        Connections.Add(portName);
        PortName = portName;
        _messageChannel = Channel.CreateUnbounded<byte>();
        _serialPort = new SerialPort(portName);
        _serialPort.DataReceived += DataReceivedHandler;
    }

    public void Open()
    {
        if (!_serialPort.IsOpen)
            _serialPort.Open();
    }

    public void Close()
    {
        if (_serialPort.IsOpen)
            _serialPort.Close();
    }

    public static string[] GetAvailablePorts()
    {
        return SerialPort.GetPortNames();
    }

    public void Write(byte[] message)
    {
        if (IsOpen) _serialPort.Write(message, 0, message.Length);
    }

    public void Write(string message)
    {
        if (IsOpen) _serialPort.Write(message);
    }

    // zdarzenie automatycznie uruchomi się na osobnym wolnym wątku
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
}
