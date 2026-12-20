using backend.SerialPortMonitor;
using backend.SerialPortMonitor.Configuration;
using backend.SerialPortMonitor.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace backend.Tests.SerialPortMonitor;

public sealed class SerialPortServiceCollectionExtensionsTests
{
    [Fact]
    public void AddSerialPortInfrastructure_ValidConfiguration_BindsOptionsAndRegistersSingletons()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["SerialPort:BaudRate"] = "57600",
                ["SerialPort:ChannelCapacity"] = "4096",
                ["SerialPort:ReadBufferSize"] = "512",
                ["SerialPort:WriteTimeoutMs"] = "2500"
            })
            .Build();

        ServiceCollection services = new();
        services.AddLogging();
        services.AddSerialPortInfrastructure(configuration);
        using ServiceProvider provider = services.BuildServiceProvider();

        SerialPortOptions options = provider.GetRequiredService<IOptions<SerialPortOptions>>().Value;
        Assert.Equal(57600, options.BaudRate);
        Assert.Equal(4096, options.ChannelCapacity);
        Assert.Equal(512, options.ReadBufferSize);
        Assert.Equal(2500, options.WriteTimeoutMs);

        ISerialPortFactory factory1 = provider.GetRequiredService<ISerialPortFactory>();
        ISerialPortFactory factory2 = provider.GetRequiredService<ISerialPortFactory>();
        ISerialPortManager manager1 = provider.GetRequiredService<ISerialPortManager>();
        ISerialPortManager manager2 = provider.GetRequiredService<ISerialPortManager>();

        Assert.IsType<SerialPortFactory>(factory1);
        Assert.IsType<SerialPortManager>(manager1);
        Assert.Same(factory1, factory2);
        Assert.Same(manager1, manager2);
    }

    [Fact]
    public void AddSerialPortInfrastructure_InvalidConfiguration_FailsFastWhenResolvingManager()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["SerialPort:BaudRate"] = "0"
            })
            .Build();

        ServiceCollection services = new();
        services.AddLogging();
        services.AddSerialPortInfrastructure(configuration);
        using ServiceProvider provider = services.BuildServiceProvider();

        Assert.Throws<ArgumentOutOfRangeException>(() => provider.GetRequiredService<ISerialPortManager>());
    }
}
