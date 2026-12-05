using System.Collections.Generic;
using backend.Configuration;
using backend.Sensors;
using Xunit;

namespace backend.Tests.Sensors;

public class SensorFactoryTests
{
    [Fact]
    public void Build_ShouldReturnLiteralValueSensor_WhenNoListsExist()
    {
        // Arrange
        var factory = new SensorFactory();
        var dto = new SensorDto(); // Pusty DTO, brak Sensors i SensorsKeys

        // Act
        var sensor = factory.Build("uptime_ms", dto);

        // Assert
        var valueSensor = Assert.IsType<ValueSensor>(sensor);
        Assert.Equal("uptime_ms", valueSensor.Name);
    }

    [Fact]
    public void Build_ShouldReturnCompositeSensor_WhenSensorsKeysExist()
    {
        // Arrange
        var factory = new SensorFactory();
        var dto = new SensorDto
        {
            SensorsKeys = new List<string> { "axis_x", "axis_y" }
        };

        // Act
        var sensor = factory.Build("gyroSensor", dto);

        // Assert
        var composite = Assert.IsType<CompositeSensor>(sensor);
        var children = composite.GetChildren();

        Assert.Equal(2, children.Count);
        Assert.True(children.ContainsKey("axis_x"));
        Assert.True(children.ContainsKey("axis_y"));
    }

    [Fact]
    public void Build_ShouldGenerateMultipleSensors_WhenRangeIsProvided()
    {
        // Arrange
        var factory = new SensorFactory();
        var dto = new SensorDto
        {
            Sensors = new List<SensorDto>
            {
                new SensorDto { Range = "0-3" } // Oczekujemy 4 pustych sensorów: Bit_0 do Bit_3
            }
        };

        // Act
        var sensor = factory.Build("test_composite", dto);

        // Assert
        var composite = Assert.IsType<CompositeSensor>(sensor);
        var children = composite.GetChildren();

        Assert.Equal(4, children.Count);
        Assert.True(children.ContainsKey("Bit_0"));
        Assert.True(children.ContainsKey("Bit_3"));
    }

    [Fact]
    public void Build_ShouldAppendSuffixToName_WhenRangeAndNameAreProvided()
    {
        // Arrange
        var factory = new SensorFactory();
        var dto = new SensorDto
        {
            Sensors = new List<SensorDto>
            {
                new SensorDto { Name = "N2_PRESSURE", Range = "16-18" } // Oczekujemy 3 sensorów (16, 17, 18)
            }
        };

        // Act
        var sensor = factory.Build("test_composite", dto);

        // Assert
        var composite = Assert.IsType<CompositeSensor>(sensor);
        var children = composite.GetChildren();

        Assert.Equal(3, children.Count);
        Assert.True(children.ContainsKey("N2_PRESSURE_16"));
        Assert.True(children.ContainsKey("N2_PRESSURE_17"));
        Assert.True(children.ContainsKey("N2_PRESSURE_18"));
    }
}