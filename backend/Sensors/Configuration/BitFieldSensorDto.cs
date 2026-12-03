namespace backend.Sensors.Configuration;

public sealed record BitFieldSensorDto
{
    public required string Name { get; init; }
    public required string Range { get; init; }
}
