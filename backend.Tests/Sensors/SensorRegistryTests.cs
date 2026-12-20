using backend.Sensors.Configuration;
using backend.Sensors.Domain;
using backend.Sensors.Services;

namespace backend.Tests.Sensors;

public sealed class SensorRegistryTests
{
    private readonly SensorFactory _factory = new();

    [Fact]
    public void Constructor_NullConfig_ThrowsArgumentNullException()
    {
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(() => new SensorRegistry(null!, _factory));

        Assert.Equal("config", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullSensorsDictionary_ThrowsArgumentNullException()
    {
        SensorConfigDto config = new() { Sensors = null! };

        Assert.Throws<ArgumentNullException>(() => new SensorRegistry(config, _factory));
    }

    [Fact]
    public void Constructor_NullFactory_ThrowsArgumentNullException()
    {
        SensorConfigDto config = new() { Sensors = [] };

        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(() => new SensorRegistry(config, null!));

        Assert.Equal("factory", exception.ParamName);
    }

    [Fact]
    public void Constructor_EmptySensors_InitializesEmptyCollectionsAndSnapshot()
    {
        SensorConfigDto config = new() { Sensors = [] };

        SensorRegistry registry = new(config, _factory);

        Assert.Empty(registry.SensorsByProtoKey);
        Assert.Empty(registry.ValueSensors);
        Assert.Empty(registry.GetSnapshot());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WhitespaceProtoKey_ThrowsArgumentException(string protoKey)
    {
        SensorConfigDto config = new()
        {
            Sensors = new Dictionary<string, SensorDto>
            {
                [protoKey] = new ValueSensorDto { Name = "ALTITUDE" }
            }
        };

        ArgumentException exception = Assert.Throws<ArgumentException>(() => new SensorRegistry(config, _factory));

        Assert.Equal("config", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullSensorDefinition_ThrowsArgumentException()
    {
        SensorConfigDto config = new()
        {
            Sensors = new Dictionary<string, SensorDto>
            {
                ["altitude_m"] = null!
            }
        };

        ArgumentException exception = Assert.Throws<ArgumentException>(() => new SensorRegistry(config, _factory));

        Assert.Equal("config", exception.ParamName);
    }

    [Fact]
    public void Constructor_MixedValueAndCompositeSensors_RegistersProtoKeysAndFlattensLeafSensors()
    {
        SensorConfigDto config = CreateSampleConfig();

        SensorRegistry registry = new(config, _factory);

        Assert.Equal(2, registry.SensorsByProtoKey.Count);
        Assert.IsType<ValueSensor>(registry.SensorsByProtoKey["altitude_m"]);
        Assert.IsType<CompositeSensor>(registry.SensorsByProtoKey["recovery_flags"]);
        Assert.Equal(
            ["ALTITUDE", "SEP_1", "STAGE_1_DONE"],
            registry.ValueSensors.Select(sensor => sensor.Name).ToArray());
    }

    [Fact]
    public void Constructor_DuplicateLeafSensorNameAcrossValueSensors_ThrowsInvalidOperationException()
    {
        SensorConfigDto config = new()
        {
            Sensors = new Dictionary<string, SensorDto>
            {
                ["key_1"] = new ValueSensorDto { Name = "DUP" },
                ["key_2"] = new ValueSensorDto { Name = "DUP" }
            }
        };

        Assert.Throws<InvalidOperationException>(() => new SensorRegistry(config, _factory));
    }

    [Fact]
    public void Constructor_DuplicateLeafSensorNameAcrossValueAndComposite_ThrowsInvalidOperationException()
    {
        SensorConfigDto config = new()
        {
            Sensors = new Dictionary<string, SensorDto>
            {
                ["altitude_m"] = new ValueSensorDto { Name = "SEP_1" },
                ["recovery_flags"] = new CompositeSensorDto
                {
                    Children =
                    [
                        new BitFieldSensorDto { Name = "SEP_1", Range = "0" }
                    ]
                }
            }
        };

        Assert.Throws<InvalidOperationException>(() => new SensorRegistry(config, _factory));
    }

    [Fact]
    public void GetSnapshot_AfterUpdates_ReturnsFlatCurrentValuesAndIsIndependentOfSubsequentMutations()
    {
        SensorRegistry registry = new(CreateSampleConfig(), _factory);
        ISensor altitude = registry.SensorsByProtoKey["altitude_m"];
        ISensor recovery = registry.SensorsByProtoKey["recovery_flags"];

        altitude.UpdateValue(1234.5);
        recovery.UpdateValue(0b101); // bit 0 = 1 (SEP_1), bit 2 = 1 (STAGE_1_DONE)

        IReadOnlyDictionary<string, double> firstSnapshot = registry.GetSnapshot();

        altitude.UpdateValue(9999.0);
        recovery.UpdateValue(0b000);

        IReadOnlyDictionary<string, double> secondSnapshot = registry.GetSnapshot();

        Assert.Equal(3, firstSnapshot.Count);
        Assert.Equal(1234.5, firstSnapshot["ALTITUDE"]);
        Assert.Equal(1.0, firstSnapshot["SEP_1"]);
        Assert.Equal(1.0, firstSnapshot["STAGE_1_DONE"]);

        Assert.Equal(9999.0, secondSnapshot["ALTITUDE"]);
        Assert.Equal(0.0, secondSnapshot["SEP_1"]);
        Assert.Equal(0.0, secondSnapshot["STAGE_1_DONE"]);
    }

    private static SensorConfigDto CreateSampleConfig() =>
        new()
        {
            Sensors = new Dictionary<string, SensorDto>
            {
                ["altitude_m"] = new ValueSensorDto { Name = "ALTITUDE" },
                ["recovery_flags"] = new CompositeSensorDto
                {
                    Children =
                    [
                        new BitFieldSensorDto { Name = "SEP_1", Range = "0" },
                        new BitFieldSensorDto { Name = "STAGE_1_DONE", Range = "2" }
                    ]
                }
            }
        };
}
