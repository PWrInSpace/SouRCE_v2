namespace backend.Configuration;

public sealed record ValueSensorDto : SensorDto
{
    public required string Name { get; init; }
}
