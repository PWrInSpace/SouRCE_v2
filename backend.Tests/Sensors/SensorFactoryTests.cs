using backend.Sensors.Configuration;
using backend.Sensors.Domain;
using backend.Sensors.Services;

namespace backend.Tests.Sensors;

public sealed class SensorFactoryTests
{
    private readonly SensorFactory _factory = new();

    [Fact]
    public void Build_NullDto_ThrowsArgumentNullException()
    {
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() => _factory.Build(null!));

        Assert.Equal("dto", exception.ParamName);
    }

    [Fact]
    public void Build_ValueSensorDto_ReturnsValueSensorWithMatchingName()
    {
        ValueSensorDto dto = new() { Name = "ALTITUDE" };

        ISensor sensor = _factory.Build(dto);

        ValueSensor valueSensor = Assert.IsType<ValueSensor>(sensor);
        Assert.Equal("ALTITUDE", valueSensor.Name);
        Assert.Equal(0.0, valueSensor.Value);
    }

    [Fact]
    public void Build_CompositeSensorDto_ReturnsCompositeSensorWithParsedBitRanges()
    {
        CompositeSensorDto dto = new()
        {
            Children =
            [
                new BitFieldSensorDto { Name = "SEP_1", Range = "0" },
                new BitFieldSensorDto { Name = "N2_TEMP", Range = "7-14" }
            ]
        };

        ISensor sensor = _factory.Build(dto);

        CompositeSensor composite = Assert.IsType<CompositeSensor>(sensor);
        Assert.Equal(2, composite.Children.Count);
        Assert.Equal("SEP_1", composite.Children[0].Sensor.Name);
        Assert.Equal(new BitRange(0, 0), composite.Children[0].Range);
        Assert.Equal("N2_TEMP", composite.Children[1].Sensor.Name);
        Assert.Equal(new BitRange(7, 14), composite.Children[1].Range);

        uint rawValue = 1u | (0x3Du << 7);
        composite.UpdateValue(rawValue);

        Assert.Equal(1.0, composite.Children[0].Sensor.Value);
        Assert.Equal(0x3D, composite.Children[1].Sensor.Value);
    }

    [Fact]
    public void Build_CompositeSensorDtoWithInvalidRange_ThrowsFormatException()
    {
        CompositeSensorDto dto = new()
        {
            Children =
            [
                new BitFieldSensorDto { Name = "BAD_RANGE", Range = "not-a-range" }
            ]
        };

        Assert.Throws<FormatException>(() => _factory.Build(dto));
    }

    [Fact]
    public void Build_CompositeSensorDtoWithOverlappingRanges_ThrowsArgumentException()
    {
        CompositeSensorDto dto = new()
        {
            Children =
            [
                new BitFieldSensorDto { Name = "FIRST", Range = "0-4" },
                new BitFieldSensorDto { Name = "SECOND", Range = "4-8" }
            ]
        };

        Assert.Throws<ArgumentException>(() => _factory.Build(dto));
    }

    [Fact]
    public void Build_UnsupportedSensorDtoSubtype_ThrowsNotSupportedException()
    {
        UnknownSensorDto dto = new();

        Assert.Throws<NotSupportedException>(() => _factory.Build(dto));
    }

    private sealed record UnknownSensorDto : SensorDto;
}
