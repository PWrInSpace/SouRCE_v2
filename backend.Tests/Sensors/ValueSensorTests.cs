using backend.Sensors.Domain;

namespace backend.Tests.Sensors;

public sealed class ValueSensorTests
{
    [Fact]
    public void Constructor_ValidName_SetsNameAndInitializesValueToZero()
    {
        ValueSensor sensor = new("mcb_state");

        Assert.Equal("mcb_state", sensor.Name);
        Assert.Equal(0.0, sensor.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_NullOrWhitespaceName_ThrowsArgumentException(string? name)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new ValueSensor(name!));

        Assert.Equal("name", exception.ParamName);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(150.75)]
    [InlineData(-42.5)]
    [InlineData(123456.789)]
    public void UpdateValue_VariousValues_UpdatesCurrentValue(double newValue)
    {
        ValueSensor sensor = new("altitude");

        sensor.UpdateValue(newValue);

        Assert.Equal(newValue, sensor.Value);
    }

    [Fact]
    public void UpdateValue_CalledSequentially_OverwritesPreviousValue()
    {
        ValueSensor sensor = new("altitude");

        sensor.UpdateValue(10.5);
        sensor.UpdateValue(-3.25);

        Assert.Equal(-3.25, sensor.Value);
    }

    [Fact]
    public void GetValueSensors_ReturnsSingleElementContainingSelf()
    {
        ValueSensor sensor = new("temperature");

        ValueSensor[] leaves = sensor.GetValueSensors().ToArray();

        ValueSensor leaf = Assert.Single(leaves);
        Assert.Same(sensor, leaf);
    }
}
