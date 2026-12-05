using backend.SerialPortMonitor.Configuration;
using backend.SerialPortMonitor.Domain;

namespace backend.SerialPortMonitor.Services;

public interface ISerialPortFactory
{
    IReadOnlyList<string> GetAvailablePorts();
    IDataProvider<byte, byte[]> Create(string portName, SerialPortSettings settings);
}
