using System.Text.Json;
using backend.Sensors.Configuration;
using Microsoft.Extensions.Options;

namespace backend.Sensors.Services;

public sealed class SensorConfigLoader(IOptions<SensorOptions> options, IHostEnvironment environment)
    : ISensorConfigLoader
{
    private static readonly JsonSerializerOptions s_jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowOutOfOrderMetadataProperties = true,
        WriteIndented = true
    };

    private readonly SensorOptions _options = options.Value;

    public SensorConfigDto Load()
    {
        string path = Path.IsPathRooted(_options.ConfigPath)
            ? _options.ConfigPath
            : Path.Combine(environment.ContentRootPath, _options.ConfigPath);

        return LoadFromFile(path);
    }

    public SensorConfigDto LoadFromFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Sensor config file path cannot be null or whitespace.", nameof(filePath));
        }

        string json = File.ReadAllText(filePath);
        return Parse(json);
    }

    public SensorConfigDto Parse(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new ArgumentException("Sensor configuration JSON cannot be null or whitespace.", nameof(json));
        }

        return JsonSerializer.Deserialize<SensorConfigDto>(json, s_jsonOptions) ??
               throw new InvalidOperationException("Sensor configuration JSON deserialized to null.");
    }

    public string Serialize(SensorConfigDto config)
    {
        ArgumentNullException.ThrowIfNull(config);
        return JsonSerializer.Serialize(config, s_jsonOptions);
    }
}
