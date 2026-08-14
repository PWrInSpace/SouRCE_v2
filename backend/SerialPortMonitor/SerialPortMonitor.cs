using System.IO.Ports;
using System.Threading.Channels;

namespace backend.SerialPortMonitor;

public class SerialPortMonitor : IDataProvider
{
    private string PortName { get; }
    private readonly SerialPort _serialPort;
    private Channel<byte> MessageChannel { get; }
    private static readonly List<string> Connections = [];

    public SerialPortMonitor(string portName)
    {
        if (Connections.Contains(portName))
        {
            throw new ArgumentException($"Port name '{portName}' is already in use");
        }
        Connections.Add(portName);
        PortName = portName;
        MessageChannel = Channel.CreateUnbounded<byte>();
        _serialPort = new SerialPort(portName);
        _serialPort.DataReceived += DataReceivedHandler;
    }

    public static string[] GetAvailablePorts()
    {
        return SerialPort.GetPortNames();
    }

    public void Write(byte[] message)
    {
        _serialPort.Write(message, 0, message.Length);
    }

    public void Write(string message)
    {
        _serialPort.Write(message);
    }

    // zdarzenie automatycznie uruchomi się na osobnym wolnym wątku
    private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
    {
        _serialPort.ReadExisting().ToCharArray().ToList().ForEach(b => MessageChannel.Writer.TryWrite((byte)b));
    }
}
