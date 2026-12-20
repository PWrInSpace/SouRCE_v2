using System.Text.Json;
using backend.Sensors.Configuration;
using backend.Sensors.Services;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Moq;

namespace backend.Tests.Sensors;

public sealed class SensorConfigLoaderTests : IDisposable
{
    private readonly string _tempDir;

    public SensorConfigLoaderTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"SouRCE_v2_SensorTests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }

    [Fact]
    public void Parse_ValidJsonWithValueAndComposite_DeserializesAllSensors()
    {
        SensorConfigLoader loader = CreateLoader("Configs/SensorConfig.json");
        string json = """
            {
              // Comment allowed by ReadCommentHandling.Skip
              "Sensors": {
                "altitude_m": {
                  "Name": "ALTITUDE",
                  "type": "value"
                },
                "recovery_flags": {
                  "Children": [
                    { "Name": "SEP_1", "Range": "0" },
                    { "Name": "N2_TEMP", "Range": "7-14" }
                  ],
                  "type": "composite"
                }
              }
            }
            """;

        SensorConfigDto config = loader.Parse(json);

        Assert.Equal(2, config.Sensors.Count);
        ValueSensorDto valueDto = Assert.IsType<ValueSensorDto>(config.Sensors["altitude_m"]);
        Assert.Equal("ALTITUDE", valueDto.Name);

        CompositeSensorDto compositeDto = Assert.IsType<CompositeSensorDto>(config.Sensors["recovery_flags"]);
        Assert.Equal(2, compositeDto.Children.Count);
        Assert.Equal("SEP_1", compositeDto.Children[0].Name);
        Assert.Equal("0", compositeDto.Children[0].Range);
        Assert.Equal("N2_TEMP", compositeDto.Children[1].Name);
        Assert.Equal("7-14", compositeDto.Children[1].Range);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Parse_NullOrWhitespace_ThrowsArgumentException(string? json)
    {
        SensorConfigLoader loader = CreateLoader("Configs/SensorConfig.json");

        ArgumentException exception = Assert.Throws<ArgumentException>(() => loader.Parse(json!));

        Assert.Equal("json", exception.ParamName);
    }

    [Fact]
    public void Parse_JsonNullLiteral_ThrowsInvalidOperationException()
    {
        SensorConfigLoader loader = CreateLoader("Configs/SensorConfig.json");

        Assert.Throws<InvalidOperationException>(() => loader.Parse("null"));
    }

    [Theory]
    [InlineData("{bad")]
    [InlineData("{}")]
    [InlineData("""{"sensors":{"altitude_m":{"type":"value"}}}""")]
    [InlineData("""{"sensors":{"x":{"type":"unknown","name":"X"}}}""")]
    public void Parse_InvalidJsonOrMissingRequiredOrUnknownType_ThrowsJsonException(string json)
    {
        SensorConfigLoader loader = CreateLoader("Configs/SensorConfig.json");

        Assert.Throws<JsonException>(() => loader.Parse(json));
    }

    [Fact]
    public void Serialize_NullConfig_ThrowsArgumentNullException()
    {
        SensorConfigLoader loader = CreateLoader("Configs/SensorConfig.json");

        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() => loader.Serialize(null!));

        Assert.Equal("config", exception.ParamName);
    }

    [Fact]
    public void Serialize_ValidConfig_RoundTripsThroughParse()
    {
        SensorConfigLoader loader = CreateLoader("Configs/SensorConfig.json");
        SensorConfigDto original = new()
        {
            Sensors = new Dictionary<string, SensorDto>
            {
                ["altitude_m"] = new ValueSensorDto { Name = "ALTITUDE" },
                ["flags"] = new CompositeSensorDto
                {
                    Children =
                    [
                        new BitFieldSensorDto { Name = "SEP_1", Range = "0" },
                        new BitFieldSensorDto { Name = "TEMP", Range = "1-8" }
                    ]
                }
            }
        };

        string json = loader.Serialize(original);
        SensorConfigDto roundTripped = loader.Parse(json);

        Assert.Equal(2, roundTripped.Sensors.Count);
        ValueSensorDto valueDto = Assert.IsType<ValueSensorDto>(roundTripped.Sensors["altitude_m"]);
        Assert.Equal("ALTITUDE", valueDto.Name);

        CompositeSensorDto compositeDto = Assert.IsType<CompositeSensorDto>(roundTripped.Sensors["flags"]);
        Assert.Equal(2, compositeDto.Children.Count);
        Assert.Equal(new BitFieldSensorDto { Name = "SEP_1", Range = "0" }, compositeDto.Children[0]);
        Assert.Equal(new BitFieldSensorDto { Name = "TEMP", Range = "1-8" }, compositeDto.Children[1]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void LoadFromFile_NullOrWhitespacePath_ThrowsArgumentException(string? path)
    {
        SensorConfigLoader loader = CreateLoader("Configs/SensorConfig.json");

        ArgumentException exception = Assert.Throws<ArgumentException>(() => loader.LoadFromFile(path!));

        Assert.Equal("filePath", exception.ParamName);
    }

    [Fact]
    public void LoadFromFile_MissingFile_ThrowsFileNotFoundException()
    {
        SensorConfigLoader loader = CreateLoader("Configs/SensorConfig.json");
        string missingPath = Path.Combine(_tempDir, "does-not-exist.json");

        Assert.Throws<FileNotFoundException>(() => loader.LoadFromFile(missingPath));
    }

    [Fact]
    public void LoadFromFile_ValidFile_ParsesConfigFromDisk()
    {
        string filePath = Path.Combine(_tempDir, "sensors.json");
        File.WriteAllText(filePath, """{"sensors":{"mcb_state":{"type":"value","name":"OBC_STATE"}}}""");
        SensorConfigLoader loader = CreateLoader("unused.json");

        SensorConfigDto config = loader.LoadFromFile(filePath);

        ValueSensorDto dto = Assert.IsType<ValueSensorDto>(Assert.Single(config.Sensors).Value);
        Assert.Equal("OBC_STATE", dto.Name);
    }

    [Fact]
    public void Load_RelativeConfigPath_ResolvesAgainstContentRootPath()
    {
        string configDir = Path.Combine(_tempDir, "Configs");
        Directory.CreateDirectory(configDir);
        string filePath = Path.Combine(configDir, "test.json");
        File.WriteAllText(filePath, """{"sensors":{"altitude_m":{"type":"value","name":"ALTITUDE"}}}""");
        SensorConfigLoader loader = CreateLoader("Configs/test.json", _tempDir);

        SensorConfigDto config = loader.Load();

        ValueSensorDto dto = Assert.IsType<ValueSensorDto>(config.Sensors["altitude_m"]);
        Assert.Equal("ALTITUDE", dto.Name);
    }

    [Fact]
    public void Load_RootedConfigPath_LoadsDirectlyWithoutContentRootPrefix()
    {
        string filePath = Path.Combine(_tempDir, "absolute.json");
        File.WriteAllText(filePath, """{"sensors":{"altitude_m":{"type":"value","name":"ABS_ALT"}}}""");
        string nonExistentRoot = Path.Combine(_tempDir, "missing-root");
        SensorConfigLoader loader = CreateLoader(filePath, nonExistentRoot);

        SensorConfigDto config = loader.Load();

        ValueSensorDto dto = Assert.IsType<ValueSensorDto>(config.Sensors["altitude_m"]);
        Assert.Equal("ABS_ALT", dto.Name);
    }

    private SensorConfigLoader CreateLoader(string configPath, string? contentRootPath = null)
    {
        IOptions<SensorOptions> options = Options.Create(new SensorOptions { ConfigPath = configPath });
        Mock<IHostEnvironment> environment = new();
        environment.Setup(env => env.ContentRootPath).Returns(contentRootPath ?? _tempDir);

        return new SensorConfigLoader(options, environment.Object);
    }
}
