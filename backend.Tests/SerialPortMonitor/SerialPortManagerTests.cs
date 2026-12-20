using backend.SerialPortMonitor.Domain;
using backend.SerialPortMonitor.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace backend.Tests.SerialPortMonitor;

public sealed class SerialPortManagerTests
{
    private readonly Mock<ISerialPortFactory> _factoryMock = new();

    [Fact]
    public void Constructor_NullFactory_ThrowsArgumentNullException()
    {
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => new SerialPortManager(null!, NullLogger<SerialPortManager>.Instance));

        Assert.Equal("factory", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullLogger_ThrowsArgumentNullException()
    {
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => new SerialPortManager(_factoryMock.Object, null!));

        Assert.Equal("logger", exception.ParamName);
    }

    [Fact]
    public void GetAvailablePorts_DelegatesToFactory()
    {
        string[] expectedPorts = ["/dev/ttyUSB0", "/dev/ttyACM0"];
        _factoryMock.Setup(factory => factory.GetAvailablePorts()).Returns(expectedPorts);
        using SerialPortManager manager = CreateManager();

        IReadOnlyList<string> ports = manager.GetAvailablePorts();

        Assert.Equal(expectedPorts, ports);
        _factoryMock.Verify(factory => factory.GetAvailablePorts(), Times.Once);
    }

    [Fact]
    public void GetUsedPorts_InitiallyEmpty_AndTracksConnectedPorts()
    {
        Mock<IDataProvider<byte, byte[]>> port1 = new();
        Mock<IDataProvider<byte, byte[]>> port2 = new();
        _factoryMock.Setup(factory => factory.Create("/dev/ttyUSB0")).Returns(port1.Object);
        _factoryMock.Setup(factory => factory.Create("/dev/ttyUSB1")).Returns(port2.Object);
        using SerialPortManager manager = CreateManager();

        Assert.Empty(manager.GetUsedPorts());

        manager.Connect("/dev/ttyUSB0");
        manager.Connect("/dev/ttyUSB1");

        IReadOnlyList<string> usedPorts = manager.GetUsedPorts();
        Assert.Equal(2, usedPorts.Count);
        Assert.Contains("/dev/ttyUSB0", usedPorts);
        Assert.Contains("/dev/ttyUSB1", usedPorts);
    }

    [Fact]
    public void Connect_ValidPort_TrimsNameCreatesOpensAndRegistersConnection()
    {
        Mock<IDataProvider<byte, byte[]>> provider = new();
        _factoryMock.Setup(factory => factory.Create("/dev/ttyUSB0")).Returns(provider.Object);
        using SerialPortManager manager = CreateManager();

        IDataProvider<byte, byte[]> connected = manager.Connect("  /dev/ttyUSB0  ");

        Assert.Same(provider.Object, connected);
        Assert.Equal(["/dev/ttyUSB0"], manager.GetUsedPorts());
        Assert.True(manager.TryGetConnection("/dev/ttyUSB0", out IDataProvider<byte, byte[]>? resolved));
        Assert.Same(provider.Object, resolved);
        _factoryMock.Verify(factory => factory.Create("/dev/ttyUSB0"), Times.Once);
        provider.Verify(p => p.Open(), Times.Once);
    }

    [Fact]
    public void Connect_NullPortName_ThrowsArgumentNullException()
    {
        using SerialPortManager manager = CreateManager();

        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() => manager.Connect(null!));

        Assert.Equal("portName", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Connect_EmptyOrWhitespacePortName_ThrowsArgumentException(string portName)
    {
        using SerialPortManager manager = CreateManager();

        ArgumentException exception = Assert.Throws<ArgumentException>(() => manager.Connect(portName));

        Assert.Equal("portName", exception.ParamName);
    }

    [Fact]
    public void Connect_AlreadyConnectedPort_ThrowsInvalidOperationExceptionWithoutCallingFactoryAgain()
    {
        Mock<IDataProvider<byte, byte[]>> provider = new();
        _factoryMock.Setup(factory => factory.Create("/dev/ttyUSB0")).Returns(provider.Object);
        using SerialPortManager manager = CreateManager();
        manager.Connect("/dev/ttyUSB0");

        Assert.Throws<InvalidOperationException>(() => manager.Connect("  /dev/ttyUSB0 "));

        _factoryMock.Verify(factory => factory.Create(It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public void Connect_WhenOpenThrows_DisposesProviderRethrowsAndDoesNotRegisterPort()
    {
        Mock<IDataProvider<byte, byte[]>> failingProvider = new();
        failingProvider.Setup(p => p.Open()).Throws(new IOException("Port busy"));
        Mock<IDataProvider<byte, byte[]>> healthyProvider = new();

        _factoryMock
            .SetupSequence(factory => factory.Create("/dev/ttyUSB0"))
            .Returns(failingProvider.Object)
            .Returns(healthyProvider.Object);
        using SerialPortManager manager = CreateManager();

        Assert.Throws<IOException>(() => manager.Connect("/dev/ttyUSB0"));
        Assert.Empty(manager.GetUsedPorts());
        failingProvider.Verify(p => p.Dispose(), Times.Once);

        IDataProvider<byte, byte[]> retried = manager.Connect("/dev/ttyUSB0");
        Assert.Same(healthyProvider.Object, retried);
        Assert.Single(manager.GetUsedPorts());
    }

    [Fact]
    public void Disconnect_ConnectedPort_TrimsNameDisposesProviderAndReturnsTrue()
    {
        Mock<IDataProvider<byte, byte[]>> provider = new();
        _factoryMock.Setup(factory => factory.Create("/dev/ttyUSB0")).Returns(provider.Object);
        using SerialPortManager manager = CreateManager();
        manager.Connect("/dev/ttyUSB0");

        bool firstResult = manager.Disconnect("  /dev/ttyUSB0  ");
        bool secondResult = manager.Disconnect("/dev/ttyUSB0");

        Assert.True(firstResult);
        Assert.False(secondResult);
        Assert.Empty(manager.GetUsedPorts());
        provider.Verify(p => p.Dispose(), Times.Once);
    }

    [Fact]
    public void Disconnect_UnknownPort_ReturnsFalse()
    {
        using SerialPortManager manager = CreateManager();

        Assert.False(manager.Disconnect("/dev/ttyUSB9"));
    }

    [Fact]
    public void Disconnect_NullPortName_ThrowsArgumentNullException()
    {
        using SerialPortManager manager = CreateManager();

        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() => manager.Disconnect(null!));

        Assert.Equal("portName", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Disconnect_EmptyOrWhitespacePortName_ThrowsArgumentException(string portName)
    {
        using SerialPortManager manager = CreateManager();

        ArgumentException exception = Assert.Throws<ArgumentException>(() => manager.Disconnect(portName));

        Assert.Equal("portName", exception.ParamName);
    }

    [Fact]
    public void Disconnect_WhenProviderDisposeThrows_StillRemovesPortAndReturnsTrue()
    {
        Mock<IDataProvider<byte, byte[]>> provider = new();
        provider.Setup(p => p.Dispose()).Throws(new InvalidOperationException("Dispose failed"));
        _factoryMock.Setup(factory => factory.Create("/dev/ttyUSB0")).Returns(provider.Object);
        using SerialPortManager manager = CreateManager();
        manager.Connect("/dev/ttyUSB0");

        bool disconnected = manager.Disconnect("/dev/ttyUSB0");

        Assert.True(disconnected);
        Assert.Empty(manager.GetUsedPorts());
        provider.Verify(p => p.Dispose(), Times.Once);
    }

    [Fact]
    public void DisconnectAll_DisposesAllProvidersEvenIfOneThrows_AndClearsUsedPorts()
    {
        Mock<IDataProvider<byte, byte[]>> port1 = new();
        port1.Setup(p => p.Dispose()).Throws(new IOException("First dispose error"));
        Mock<IDataProvider<byte, byte[]>> port2 = new();
        _factoryMock.Setup(factory => factory.Create("/dev/ttyUSB0")).Returns(port1.Object);
        _factoryMock.Setup(factory => factory.Create("/dev/ttyUSB1")).Returns(port2.Object);
        using SerialPortManager manager = CreateManager();
        manager.Connect("/dev/ttyUSB0");
        manager.Connect("/dev/ttyUSB1");

        Exception? exception = Record.Exception(manager.DisconnectAll);

        Assert.Null(exception);
        Assert.Empty(manager.GetUsedPorts());
        port1.Verify(p => p.Dispose(), Times.Once);
        port2.Verify(p => p.Dispose(), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("/dev/unknown")]
    public void TryGetConnection_NullOrWhitespaceOrUnknown_ReturnsFalseAndNullConnection(string? portName)
    {
        using SerialPortManager manager = CreateManager();

        bool found = manager.TryGetConnection(portName!, out IDataProvider<byte, byte[]>? connection);

        Assert.False(found);
        Assert.Null(connection);
    }

    [Fact]
    public void TryGetConnection_ConnectedPortWithWhitespace_ReturnsTrueAndProvider()
    {
        Mock<IDataProvider<byte, byte[]>> provider = new();
        _factoryMock.Setup(factory => factory.Create("/dev/ttyUSB0")).Returns(provider.Object);
        using SerialPortManager manager = CreateManager();
        manager.Connect("/dev/ttyUSB0");

        bool found = manager.TryGetConnection("  /dev/ttyUSB0  ", out IDataProvider<byte, byte[]>? connection);

        Assert.True(found);
        Assert.Same(provider.Object, connection);
    }

    [Fact]
    public void Dispose_DisposesAllActiveProvidersOnceEvenIfOneThrows_AndIsIdempotent()
    {
        Mock<IDataProvider<byte, byte[]>> port1 = new();
        port1.Setup(p => p.Dispose()).Throws(new IOException("Dispose error"));
        Mock<IDataProvider<byte, byte[]>> port2 = new();
        _factoryMock.Setup(factory => factory.Create("/dev/ttyUSB0")).Returns(port1.Object);
        _factoryMock.Setup(factory => factory.Create("/dev/ttyUSB1")).Returns(port2.Object);
        SerialPortManager manager = CreateManager();
        manager.Connect("/dev/ttyUSB0");
        manager.Connect("/dev/ttyUSB1");

        Exception? firstDispose = Record.Exception(manager.Dispose);
        Exception? secondDispose = Record.Exception(manager.Dispose);

        Assert.Null(firstDispose);
        Assert.Null(secondDispose);
        port1.Verify(p => p.Dispose(), Times.Once);
        port2.Verify(p => p.Dispose(), Times.Once);
    }

    [Fact]
    public void AfterDispose_PublicOperations_ThrowObjectDisposedException()
    {
        SerialPortManager manager = CreateManager();
        manager.Dispose();

        Assert.Throws<ObjectDisposedException>(manager.GetAvailablePorts);
        Assert.Throws<ObjectDisposedException>(manager.GetUsedPorts);
        Assert.Throws<ObjectDisposedException>(() => manager.Connect("/dev/ttyUSB0"));
        Assert.Throws<ObjectDisposedException>(() => manager.Disconnect("/dev/ttyUSB0"));
        Assert.Throws<ObjectDisposedException>(manager.DisconnectAll);
        Assert.Throws<ObjectDisposedException>(() => manager.TryGetConnection("/dev/ttyUSB0", out _));
        Assert.Throws<ObjectDisposedException>(() => manager.TryGetConnection("   ", out _));
    }

    private SerialPortManager CreateManager() =>
        new(_factoryMock.Object, NullLogger<SerialPortManager>.Instance);
}
