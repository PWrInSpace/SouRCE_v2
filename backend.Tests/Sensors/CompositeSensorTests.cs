using backend.Sensors.Domain;

namespace backend.Tests.Sensors;

public sealed class CompositeSensorTests
{
    [Fact]
    public void Constructor_ValidChildren_ExposesChildrenAndValueSensorsInOrder()
    {
        ValueSensor sep1 = new("SEP_1");
        ValueSensor sep2 = new("SEP_2");
        BitFieldSensor[] children =
        [
            new(sep1, new BitRange(0, 0)),
            new(sep2, new BitRange(1, 2))
        ];

        CompositeSensor composite = new(children);

        Assert.Equal(2, composite.Children.Count);
        Assert.Same(sep1, composite.Children[0].Sensor);
        Assert.Same(sep2, composite.Children[1].Sensor);
        Assert.Equal<ValueSensor>([sep1, sep2], composite.GetValueSensors().ToArray());
    }

    [Fact]
    public void Constructor_NullChildren_ThrowsArgumentNullException()
    {
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() => new CompositeSensor(null!));

        Assert.Equal("children", exception.ParamName);
    }

    [Fact]
    public void Constructor_EmptyChildren_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new CompositeSensor([]));

        Assert.Equal("children", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullChildEntry_ThrowsArgumentNullException()
    {
        BitFieldSensor[] children = [null!];

        Assert.Throws<ArgumentNullException>(() => new CompositeSensor(children));
    }

    [Fact]
    public void Constructor_ChildWithNullSensor_ThrowsArgumentNullException()
    {
        BitFieldSensor[] children = [new(null!, new BitRange(0, 0))];

        Assert.Throws<ArgumentNullException>(() => new CompositeSensor(children));
    }

    [Fact]
    public void Constructor_DuplicateChildName_ThrowsArgumentException()
    {
        BitFieldSensor[] children =
        [
            new(new ValueSensor("SEP_1"), new BitRange(0, 0)),
            new(new ValueSensor("SEP_1"), new BitRange(1, 1))
        ];

        ArgumentException exception = Assert.Throws<ArgumentException>(() => new CompositeSensor(children));

        Assert.Equal("children", exception.ParamName);
    }

    [Fact]
    public void Constructor_DifferentCaseChildNamesOnDisjointRanges_Succeeds()
    {
        BitFieldSensor[] children =
        [
            new(new ValueSensor("sep_1"), new BitRange(0, 0)),
            new(new ValueSensor("SEP_1"), new BitRange(1, 1))
        ];

        CompositeSensor composite = new(children);

        Assert.Equal(2, composite.Children.Count);
    }

    [Theory]
    [InlineData(2, 2, 2, 2)]
    [InlineData(2, 6, 4, 8)]
    [InlineData(0, 3, 3, 7)]
    public void Constructor_OverlappingBitRanges_ThrowsArgumentException(
        int startA,
        int endA,
        int startB,
        int endB)
    {
        BitFieldSensor[] children =
        [
            new(new ValueSensor("FIELD_A"), new BitRange(startA, endA)),
            new(new ValueSensor("FIELD_B"), new BitRange(startB, endB))
        ];

        ArgumentException exception = Assert.Throws<ArgumentException>(() => new CompositeSensor(children));

        Assert.Equal("children", exception.ParamName);
    }

    [Fact]
    public void UpdateValue_ValidUnsigned32BitInteger_ExtractsAllBitFieldsAndIgnoresUnusedBits()
    {
        ValueSensor chargerTemp = new("N2_VENT_CHARGER_TEMP");
        ValueSensor charging = new("N2_VENT_CHARGING");
        ValueSensor consumption = new("N2_VENT_CONSUMPTION");
        CompositeSensor composite = new(
        [
            new(chargerTemp, new BitRange(7, 14)),
            new(charging, new BitRange(15, 15)),
            new(consumption, new BitRange(16, 23))
        ]);

        // Set unused bits 0-6 and 24-31 to 1 to ensure they do not leak into extracted fields.
        uint unusedMask = 0xFF00007Fu;
        uint expectedTemp = 0x5Au;
        uint expectedCharging = 1u;
        uint expectedConsumption = 0xA3u;
        uint rawValue = unusedMask | (expectedTemp << 7) | (expectedCharging << 15) | (expectedConsumption << 16);

        composite.UpdateValue(rawValue);

        Assert.Equal(expectedTemp, chargerTemp.Value);
        Assert.Equal(expectedCharging, charging.Value);
        Assert.Equal(expectedConsumption, consumption.Value);
    }

    [Theory]
    [InlineData(0.0, 0.0, 0.0)]
    [InlineData(uint.MaxValue, 1.0, 255.0)]
    public void UpdateValue_BoundaryUnsigned32BitValues_ExtractsExpectedFields(
        double rawValue,
        double expectedLsb,
        double expectedTopByte)
    {
        ValueSensor lsb = new("LSB");
        ValueSensor topByte = new("TOP_BYTE");
        CompositeSensor composite = new(
        [
            new(lsb, new BitRange(0, 0)),
            new(topByte, new BitRange(24, 31))
        ]);

        composite.UpdateValue(rawValue);

        Assert.Equal(expectedLsb, lsb.Value);
        Assert.Equal(expectedTopByte, topByte.Value);
    }

    [Theory]
    [InlineData(-1.0)]
    [InlineData(4294967296.0)]
    [InlineData(1.5)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void UpdateValue_InvalidDoubleValue_ThrowsArgumentOutOfRangeException(double invalidValue)
    {
        CompositeSensor composite = new([new(new ValueSensor("FLAG"), new BitRange(0, 0))]);

        ArgumentOutOfRangeException exception =
            Assert.Throws<ArgumentOutOfRangeException>(() => composite.UpdateValue(invalidValue));

        Assert.Equal("newValue", exception.ParamName);
    }
}
