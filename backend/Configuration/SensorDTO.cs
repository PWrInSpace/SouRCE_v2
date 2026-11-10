using System.Collections.Generic;

namespace backend.Configuration;

public class SensorDTO
{
    public string? Name { get; set; }
    public string? Range { get; set; }
    public List<SensorDTO>? Sensors { get; set; }
    public List<string>? SensorsKeys { get; set; }
}
