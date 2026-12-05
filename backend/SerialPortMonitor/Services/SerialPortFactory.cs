using System.IO.Ports;
using backend.SerialPortMonitor.Configuration;
using backend.SerialPortMonitor.Domain;

namespace backend.SerialPortMonitor.Services;

public sealed class SerialPortFactory(ILoggerFactory loggerFactory) : ISerialPortFactory
{
    public IReadOnlyList<string> GetAvailablePorts()
    {
        return SerialPort.GetPortNames();
    }

    public IDataProvider<byte, byte[]> Create(string portName, SerialPortSettings settings)
    {
        ILogger<SerialPortMonitor> logger = loggerFactory.CreateLogger<SerialPortMonitor>();
        return new SerialPortMonitor(portName, settings, logger);
    }
}
