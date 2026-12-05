using System.Diagnostics.CodeAnalysis;
using backend.SerialPortMonitor.Configuration;
using backend.SerialPortMonitor.Domain;

namespace backend.SerialPortMonitor.Services;

public interface ISerialPortManager
{
    IReadOnlyList<string> GetAvailablePorts();
    IReadOnlyList<string> GetUsedPorts();
    IDataProvider<byte, byte[]> Connect(string portName, SerialPortSettings? settings = null);
    bool Disconnect(string portName);
    void DisconnectAll();
    bool TryGetConnection(string portName, [NotNullWhen(true)] out IDataProvider<byte, byte[]>? connection);
}
