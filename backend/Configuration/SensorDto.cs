namespace backend.Configuration;

public class SensorDto
{
    public string? Name { get; init; }
    public string? Range { get; init; }
    public List<SensorDto>? Sensors { get; init; }
    public List<string>? SensorsKeys { get; init; }
}
