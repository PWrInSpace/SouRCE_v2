using System.IO.Ports;
using backend.SerialPortMonitor.Configuration;

namespace backend.Tests.SerialPortMonitor;

public sealed class SerialPortOptionsTests
{
    [Fact]
    public void Defaults_HaveExpectedValues()
    {
        SerialPortOptions options = new();

        Assert.Equal("SerialPort", SerialPortOptions.SectionName);
        Assert.Equal(115200, options.BaudRate);
        Assert.Equal(16384, options.ChannelCapacity);
        Assert.Equal(1024, options.ReadBufferSize);
        Assert.Equal(1000, options.WriteTimeoutMs);
    }

    [Fact]
    public void Validate_DefaultOptions_DoesNotThrow()
    {
        SerialPortOptions options = new();

        Exception? exception = Record.Exception(options.Validate);

        Assert.Null(exception);
    }

    [Fact]
    public void Validate_InfiniteWriteTimeout_DoesNotThrow()
    {
        SerialPortOptions options = new()
        {
            WriteTimeoutMs = SerialPort.InfiniteTimeout
        };

        Exception? exception = Record.Exception(options.Validate);

        Assert.Null(exception);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-9600)]
    public void Validate_InvalidBaudRate_ThrowsArgumentOutOfRangeException(int baudRate)
    {
        SerialPortOptions options = new() { BaudRate = baudRate };

        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(options.Validate);

        Assert.Equal("BaudRate", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_InvalidChannelCapacity_ThrowsArgumentOutOfRangeException(int channelCapacity)
    {
        SerialPortOptions options = new() { ChannelCapacity = channelCapacity };

        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(options.Validate);

        Assert.Equal("ChannelCapacity", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-16)]
    public void Validate_InvalidReadBufferSize_ThrowsArgumentOutOfRangeException(int readBufferSize)
    {
        SerialPortOptions options = new() { ReadBufferSize = readBufferSize };

        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(options.Validate);

        Assert.Equal("ReadBufferSize", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    [InlineData(-100)]
    public void Validate_InvalidWriteTimeoutMs_ThrowsArgumentOutOfRangeException(int writeTimeoutMs)
    {
        SerialPortOptions options = new() { WriteTimeoutMs = writeTimeoutMs };

        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(options.Validate);

        Assert.Equal("WriteTimeoutMs", exception.ParamName);
    }
}
