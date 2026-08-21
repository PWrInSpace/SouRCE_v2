using System.Linq;
using System.Text.Json;
using backend.Configuration;

namespace backend.Sensors;

public class SensorFactory
{
    public ISensor Build(string fallbackName, SensorDto dto)
    {
        string name = string.IsNullOrWhiteSpace(dto.Name) ? fallbackName : dto.Name;

        bool hasNestedList = dto.Sensors != null && dto.Sensors.Count > 0;
        bool hasKeysList = dto.SensorsKeys != null && dto.SensorsKeys.Count > 0;

        bool hasDynamicObjects = dto.DynamicChildren != null &&
                         dto.DynamicChildren.Any(c => c.Key != "command" && c.Value.ValueKind == JsonValueKind.Object);

        if (hasNestedList || hasKeysList || hasDynamicObjects)
        {
            return BuildComposite(name, dto);
        }

        return new ValueSensor(name);
    }

    private CompositeSensor BuildComposite(string name, SensorDto dto)
    {
        var composite = new CompositeSensor(name);

        if (dto.Sensors != null)
        {
            for (int i = 0; i < dto.Sensors.Count; i++)
            {
                var childDto = dto.Sensors[i];
                string childName = string.IsNullOrWhiteSpace(childDto.Name) ? $"Bit_{i}" : childDto.Name;
                composite.AddChild(childName, Build(childName, childDto));
            }
        }

        if (dto.SensorsKeys != null)
        {
            foreach (var key in dto.SensorsKeys)
            {
                composite.AddChild(key, new ValueSensor(key));
            }
        }

        if (dto.DynamicChildren != null)
        {
            foreach (var (key, jsonElement) in dto.DynamicChildren)
            {
                if (key == "command") continue;

                if (jsonElement.ValueKind == JsonValueKind.Object)
                {
                    var childDto = jsonElement.Deserialize<SensorDto>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (childDto != null)
                    {
                        composite.AddChild(key, Build(key, childDto));
                    }
                }
            }
        }

        return composite;
    }
}
