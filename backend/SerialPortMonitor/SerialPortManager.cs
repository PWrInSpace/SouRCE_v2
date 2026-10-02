using System.Collections.Concurrent;
using System.IO.Ports;

namespace backend.SerialPortMonitor;

public class SerialPortManager : ISerialPortManager, IDisposable
{
    private readonly ConcurrentDictionary<string, IDataProvider<byte, byte[]>> _connections = new();

    public string[] GetAvailablePorts()
    {
        return SerialPort.GetPortNames();
    }

    public string[] GetUsedPorts()
    {
        throw new NotImplementedException();
    }

    public IDataProvider<byte, byte[]> Connect(string portName)
    {
        throw new NotImplementedException();
    }

    public void Disconnect(string portName)
    {
        throw new NotImplementedException();
    }

    public IDataProvider<byte, byte[]> GetConnection(string portName)
    {
        throw new NotImplementedException();
    }

    public void Dispose()
    {
        throw new NotImplementedException();
    }
}
