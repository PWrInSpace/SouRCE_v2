namespace backend.SerialPortMonitor;

public interface ISerialPortManager
{
    string[] GetAvailablePorts();
    string[] GetUsedPorts();
    IDataProvider<byte, byte[]> Connect(String portName);
    void Disconnect(String portName);
    IDataProvider<byte, byte[]> GetConnection(String portName);
}
