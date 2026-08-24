using System.Text.Json;
using backend.Configuration;
using backend.Sensors;
using Xunit;

namespace backend.Tests;

public class SensorFactoryTests
{
    [Fact]
    public void Build_ShouldReturnLiteralValueSensor_WhenNoDynamicChildrenExist()
    {
        // Arrange
        var factory = new SensorFactory();
        var dto = new SensorDTO();

        // Act
        var sensor = factory.Build("uptime_ms", dto);

        // Assert
        var valueSensor = Assert.IsType<ValueSensor>(sensor);
        Assert.Equal("uptime_ms", valueSensor.Name);
    }

    [Fact]
    public void Build_ShouldReturnCompositeSensor_WhenDynamicDataOrKeysExist()
    {
        // Arrange
        var factory = new SensorFactory();
        string json = @"{
            ""sensorsKeys"": [ ""axis_x"", ""axis_y"" ],
            ""command"": { ""reset"": {} }
        }";
        var dto = JsonSerializer.Deserialize<SensorDTO>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        // Act
        var sensor = factory.Build("gyroSensor", dto!);

        // Assert
        var composite = Assert.IsType<CompositeSensor>(sensor);
        var children = composite.GetChildren();

        Assert.Equal(2, children.Count);
        Assert.True(children.ContainsKey("axis_x"));
        Assert.True(children.ContainsKey("axis_y"));
        Assert.False(children.ContainsKey("command"), "Fabryka powinna ignorować pole 'command'.");
    }
}
