using backend.SerialPortMonitor.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using SerialPortMonitorService = backend.SerialPortMonitor.Services.SerialPortMonitor;

namespace backend.Tests.SerialPortMonitor;

public sealed class SerialPortMonitorTests
{
    [Fact]
    public void Constructor_ValidArguments_TrimsPortNameAndInitializesClosedWithOpenChannel()
    {
        using SerialPortMonitorService monitor = CreateMonitor("  /dev/ttyUSB0  ");

        Assert.Equal("/dev/ttyUSB0", monitor.PortName);
        Assert.False(monitor.IsOpen);
        Assert.False(monitor.MessageChannel.Completion.IsCompleted);
    }

    [Fact]
    public void Constructor_NullPortName_ThrowsArgumentNullException()
    {
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => new SerialPortMonitorService(
                null!,
                new SerialPortOptions(),
                NullLogger<SerialPortMonitorService>.Instance));

        Assert.Equal("portName", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyOrWhitespacePortName_ThrowsArgumentException(string portName)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => new SerialPortMonitorService(
                portName,
                new SerialPortOptions(),
                NullLogger<SerialPortMonitorService>.Instance));

        Assert.Equal("portName", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullOptions_ThrowsArgumentNullException()
    {
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => new SerialPortMonitorService(
                "/dev/ttyUSB0",
                null!,
                NullLogger<SerialPortMonitorService>.Instance));

        Assert.Equal("options", exception.ParamName);
    }

    [Fact]
    public void Constructor_InvalidOptions_ThrowsArgumentOutOfRangeException()
    {
        SerialPortOptions invalidOptions = new() { ChannelCapacity = 0 };

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new SerialPortMonitorService(
                "/dev/ttyUSB0",
                invalidOptions,
                NullLogger<SerialPortMonitorService>.Instance));
    }

    [Fact]
    public void Constructor_NullLogger_ThrowsArgumentNullException()
    {
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => new SerialPortMonitorService(
                "/dev/ttyUSB0",
                new SerialPortOptions(),
                null!));

        Assert.Equal("logger", exception.ParamName);
    }

    [Fact]
    public void Write_NullMessage_ThrowsArgumentNullException()
    {
        using SerialPortMonitorService monitor = CreateMonitor();

        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() => monitor.Write(null!));

        Assert.Equal("message", exception.ParamName);
    }

    [Fact]
    public void Write_EmptyMessageOnClosedPort_DoesNotThrow()
    {
        using SerialPortMonitorService monitor = CreateMonitor();

        Exception? exception = Record.Exception(() => monitor.Write([]));

        Assert.Null(exception);
    }

    [Fact]
    public void Write_NonEmptyMessageOnClosedPort_ThrowsInvalidOperationException()
    {
        using SerialPortMonitorService monitor = CreateMonitor();

        Assert.Throws<InvalidOperationException>(() => monitor.Write([0x01, 0x02]));
    }

    [Fact]
    public void Close_WhenNotOpen_IsSafeNoOp()
    {
        using SerialPortMonitorService monitor = CreateMonitor();

        Exception? exception = Record.Exception(monitor.Close);

        Assert.Null(exception);
        Assert.False(monitor.IsOpen);
    }

    [Fact]
    public void Dispose_CompletesMessageChannelAndIsIdempotent()
    {
        SerialPortMonitorService monitor = CreateMonitor();

        monitor.Dispose();
        Exception? secondDispose = Record.Exception(monitor.Dispose);

        Assert.Null(secondDispose);
        Assert.False(monitor.IsOpen);
        Assert.True(monitor.MessageChannel.Completion.IsCompleted);
    }

    [Fact]
    public void AfterDispose_OpenAndWriteThrowObjectDisposedException_AndCloseIsNoOp()
    {
        SerialPortMonitorService monitor = CreateMonitor();
        monitor.Dispose();

        Assert.Throws<ObjectDisposedException>(monitor.Open);
        Assert.Throws<ObjectDisposedException>(() => monitor.Write([]));
        Assert.Throws<ObjectDisposedException>(() => monitor.Write([0x01]));
        Exception? closeException = Record.Exception(monitor.Close);
        Assert.Null(closeException);
    }

    private static SerialPortMonitorService CreateMonitor(string portName = "/dev/ttyUSB0") =>
        new(portName, new SerialPortOptions(), NullLogger<SerialPortMonitorService>.Instance);
}
