using backend.SerialPortMonitor.Configuration;
using backend.SerialPortMonitor.Domain;
using backend.SerialPortMonitor.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using SerialPortMonitorService = backend.SerialPortMonitor.Services.SerialPortMonitor;

namespace backend.Tests.SerialPortMonitor;

public sealed class SerialPortFactoryTests
{
    [Fact]
    public void Constructor_NullOptions_ThrowsArgumentNullException()
    {
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => new SerialPortFactory(null!, NullLoggerFactory.Instance));

        Assert.Equal("options", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullLoggerFactory_ThrowsArgumentNullException()
    {
        IOptions<SerialPortOptions> options = Options.Create(new SerialPortOptions());

        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => new SerialPortFactory(options, null!));

        Assert.Equal("loggerFactory", exception.ParamName);
    }

    [Fact]
    public void Constructor_InvalidOptions_ThrowsArgumentOutOfRangeException()
    {
        IOptions<SerialPortOptions> options = Options.Create(new SerialPortOptions { BaudRate = 0 });

        Assert.Throws<ArgumentOutOfRangeException>(() => new SerialPortFactory(options, NullLoggerFactory.Instance));
    }

    [Fact]
    public void Create_ValidPortName_ReturnsUnopenedSerialPortMonitorWithTrimmedName()
    {
        IOptions<SerialPortOptions> options = Options.Create(new SerialPortOptions());
        SerialPortFactory factory = new(options, NullLoggerFactory.Instance);

        using IDataProvider<byte, byte[]> provider = factory.Create("  /dev/ttyUSB0  ");

        SerialPortMonitorService monitor = Assert.IsType<SerialPortMonitorService>(provider);
        Assert.Equal("/dev/ttyUSB0", monitor.PortName);
        Assert.False(monitor.IsOpen);
    }

    [Fact]
    public void Create_NullPortName_ThrowsArgumentNullException()
    {
        IOptions<SerialPortOptions> options = Options.Create(new SerialPortOptions());
        SerialPortFactory factory = new(options, NullLoggerFactory.Instance);

        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() => factory.Create(null!));

        Assert.Equal("portName", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmptyOrWhitespacePortName_ThrowsArgumentException(string portName)
    {
        IOptions<SerialPortOptions> options = Options.Create(new SerialPortOptions());
        SerialPortFactory factory = new(options, NullLoggerFactory.Instance);

        ArgumentException exception = Assert.Throws<ArgumentException>(() => factory.Create(portName));

        Assert.Equal("portName", exception.ParamName);
    }

    [Fact]
    public void GetAvailablePorts_ReturnsNonNullList()
    {
        IOptions<SerialPortOptions> options = Options.Create(new SerialPortOptions());
        SerialPortFactory factory = new(options, NullLoggerFactory.Instance);

        IReadOnlyList<string> ports = factory.GetAvailablePorts();

        Assert.NotNull(ports);
    }
}
