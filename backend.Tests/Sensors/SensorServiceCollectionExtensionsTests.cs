using backend.Sensors;
using backend.Sensors.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Moq;

namespace backend.Tests.Sensors;

public sealed class SensorServiceCollectionExtensionsTests : IDisposable
{
    private readonly string _tempDir;

    public SensorServiceCollectionExtensionsTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"SouRCE_v2_SensorDiTests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }

    [Fact]
    public void AddSensorsInfrastructure_ValidConfigFile_RegistersSingletonsAndLoadsRegistry()
    {
        string configPath = Path.Combine(_tempDir, "SensorConfig.json");
        File.WriteAllText(
            configPath,
            """{"sensors":{"altitude_m":{"type":"value","name":"ALTITUDE"}}}""");

        using ServiceProvider provider = BuildProvider(configPath);

        ISensorConfigLoader loader1 = provider.GetRequiredService<ISensorConfigLoader>();
        ISensorConfigLoader loader2 = provider.GetRequiredService<ISensorConfigLoader>();
        SensorFactory factory1 = provider.GetRequiredService<SensorFactory>();
        SensorFactory factory2 = provider.GetRequiredService<SensorFactory>();
        ISensorRegistry registry1 = provider.GetRequiredService<ISensorRegistry>();
        ISensorRegistry registry2 = provider.GetRequiredService<ISensorRegistry>();

        Assert.Same(loader1, loader2);
        Assert.Same(factory1, factory2);
        Assert.Same(registry1, registry2);
        Assert.Contains("altitude_m", registry1.SensorsByProtoKey.Keys);
        Assert.Single(registry1.ValueSensors);
        Assert.Equal("ALTITUDE", registry1.ValueSensors[0].Name);
    }

    [Fact]
    public void AddSensorsInfrastructure_MissingConfigFile_FailsFastWhenResolvingRegistry()
    {
        string missingPath = Path.Combine(_tempDir, "missing.json");

        using ServiceProvider provider = BuildProvider(missingPath);

        Assert.Throws<FileNotFoundException>(() => provider.GetRequiredService<ISensorRegistry>());
    }

    [Fact]
    public void AddSensorsInfrastructure_DuplicateSensorNamesInConfig_FailsFastWhenResolvingRegistry()
    {
        string configPath = Path.Combine(_tempDir, "DuplicateConfig.json");
        File.WriteAllText(
            configPath,
            """
            {
              "sensors": {
                "a": { "type": "value", "name": "DUP" },
                "b": { "type": "value", "name": "DUP" }
              }
            }
            """);

        using ServiceProvider provider = BuildProvider(configPath);

        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<ISensorRegistry>());
    }

    private ServiceProvider BuildProvider(string configPath)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Sensors:ConfigPath"] = configPath
            })
            .Build();

        Mock<IHostEnvironment> environment = new();
        environment.Setup(env => env.ContentRootPath).Returns(_tempDir);

        ServiceCollection services = new();
        services.AddSingleton(environment.Object);
        services.AddSensorsInfrastructure(configuration);

        return services.BuildServiceProvider();
    }
}
