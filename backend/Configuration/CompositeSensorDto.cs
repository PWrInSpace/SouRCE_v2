namespace backend.Configuration;

public sealed record CompositeSensorDto : SensorDto
{
    public required List<BitFieldSensorDto> Children { get; init; }
}
