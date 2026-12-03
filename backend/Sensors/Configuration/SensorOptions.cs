namespace backend.Sensors.Configuration;

public sealed class SensorOptions
{
    public const string SectionName = "Sensors";

    public string ConfigPath { get; set; } = "Configs/SensorConfig.json";
}
