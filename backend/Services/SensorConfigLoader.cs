using System.Text.Json;
using backend.Configuration;

namespace backend.Services;

public class SensorConfigLoader(IHostEnvironment environment) : ISensorConfigLoader
{
    private static readonly JsonSerializerOptions s_jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowOutOfOrderMetadataProperties = true,
        WriteIndented = true
    };

    public SensorConfigDto Load()
    {
        string path = Path.IsPathRooted(SensorOptions.ConfigPath)
            ? SensorOptions.ConfigPath
            : Path.Combine(environment.ContentRootPath, SensorOptions.ConfigPath);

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
