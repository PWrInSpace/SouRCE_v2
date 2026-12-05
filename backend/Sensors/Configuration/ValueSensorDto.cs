namespace backend.Sensors.Configuration;

public sealed record ValueSensorDto : SensorDto
{
    public required string Name { get; init; }
}
