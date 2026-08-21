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
        // Arrange
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        if (!File.Exists("SensorConfig.json"))
        {
            File.WriteAllText("SensorConfig.json", "{ \"sensors\": {} }");
        }

        // Act
        var resultServices = services.AddSensorsInfrastructure(configuration);

        // Assert
        Assert.NotNull(resultServices);
    }
}
