namespace backend.Sensors.Configuration;

public sealed record SensorConfigDto
{
    public required Dictionary<string, SensorDto> Sensors { get; init; }
}
