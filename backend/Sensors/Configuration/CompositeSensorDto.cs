namespace backend.Sensors.Configuration;

public sealed record CompositeSensorDto : SensorDto
{
    public required List<BitFieldSensorDto> Children { get; init; }
}
