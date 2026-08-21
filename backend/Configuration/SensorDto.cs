using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace backend.Configuration;

public class SensorDto
{
    public string? Name { get; set; }
    public List<SensorDto>? Sensors { get; set; }
    public List<string>? SensorsKeys { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? DynamicChildren { get; set; }
}
