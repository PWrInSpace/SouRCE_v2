using backend.Sensors;
using Xunit;

namespace backend.Tests;

public class ValueSensorTests
{
    [Fact]
    public void Constructor_ShouldSetPropertiesCorrectly()
    {
        // Act
        var sensor = new ValueSensor("mcb_state");

        // Assert
        Assert.Equal("mcb_state", sensor.Name);
        Assert.Equal(0.0, sensor.GetValue());
    }

    [Fact]
    public void UpdateValue_ShouldChangeCurrentValue()
    {
        // Arrange
        var sensor = new ValueSensor("altitude");

        // Act
        sensor.UpdateValue(150.75);

        // Assert
        Assert.Equal(150.75, sensor.GetValue());
    }
}
