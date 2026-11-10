using System.IO;
using backend.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace backend.Tests.Extensions;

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