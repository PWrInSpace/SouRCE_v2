using backend.Sensors;
using Xunit;

namespace backend.Tests.Sensors;

public class ValueSensorTests
{
    [Fact]
    public void Constructor_ShouldSetPropertiesCorrectly()
    {
        var sensor = new ValueSensor("mcb_state");
        Assert.Equal("mcb_state", sensor.Name);
        Assert.Equal(0.0, sensor.Value);
    }

    [Fact]
    public void UpdateValue_ShouldChangeCurrentValue()
    {
        var sensor = new ValueSensor("altitude");
        sensor.UpdateValue(150.75);
        Assert.Equal(150.75, sensor.Value);
    }
}