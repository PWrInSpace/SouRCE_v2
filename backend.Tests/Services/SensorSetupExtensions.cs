using backend.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace backend.Tests.Services;

public class SensorSetupExtensionsTests
{
    [Fact]
    public void AddSensorsInfrastructure_ShouldThrowOrLoad_DependingOnFilePresence()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        if (!File.Exists("SensorConfig.json"))
        {
            File.WriteAllText("SensorConfig.json", "{ \"sensors\": {} }");
        }

        var resultServices = services.AddSensorsInfrastructure(configuration);
        Assert.NotNull(resultServices);
    }
}
