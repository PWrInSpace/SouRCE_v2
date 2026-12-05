using System.IO.Ports;
using backend.SerialPortMonitor.Configuration;
using backend.SerialPortMonitor.Domain;
using Microsoft.Extensions.Options;

namespace backend.SerialPortMonitor.Services;

public sealed class SerialPortFactory : ISerialPortFactory
{
    private readonly SerialPortOptions _options;
    private readonly ILoggerFactory _loggerFactory;

    public SerialPortFactory(IOptions<SerialPortOptions> options, ILoggerFactory loggerFactory)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(loggerFactory);

        _options = options.Value;
        _options.Validate();
        _loggerFactory = loggerFactory;
    }

    public IReadOnlyList<string> GetAvailablePorts()
    {
        return SerialPort.GetPortNames();
    }

    public IDataProvider<byte, byte[]> Create(string portName)
    {
        ILogger<SerialPortMonitor> logger = _loggerFactory.CreateLogger<SerialPortMonitor>();
        return new SerialPortMonitor(portName, _options, logger);
    }
}
