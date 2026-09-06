using System.Collections.Generic;
using backend.Configuration;

namespace backend.Sensors;

public class SensorFactory
{
    public ISensor Build(string fallbackName, SensorDTO dto)
    {
        string name = string.IsNullOrWhiteSpace(dto.Name) ? fallbackName : dto.Name;

        bool hasNestedList = dto.Sensors != null && dto.Sensors.Count > 0;
        bool hasKeysList = dto.SensorsKeys != null && dto.SensorsKeys.Count > 0;

        if (hasNestedList || hasKeysList)
        {
            return BuildComposite(name, dto);
        }

        return new ValueSensor(name);
    }

    private CompositeSensor BuildComposite(string name, SensorDTO dto)
    {
        var composite = new CompositeSensor(name);

        AddNestedSensors(composite, dto.Sensors);
        AddKeySensors(composite, dto.SensorsKeys);

        return composite;
    }

    private void AddNestedSensors(CompositeSensor composite, List<SensorDTO>? sensors)
    {
        if (sensors == null) return;

        int childIndex = 0;

        foreach (var childDto in sensors)
        {
            var (start, count) = ParseRange(childDto.Range);

            for (int i = 0; i < count; i++)
            {
                int currentSuffix = start + i;
                string childName;

                if (string.IsNullOrWhiteSpace(childDto.Name))
                {
                    // Fallback to sequential Bit_X for unnamed sensors based on position
                    childName = $"Bit_{childIndex}";
                }
                else if (count > 1)
                {
                    // Append the calculated suffix for ranged named sensors (e.g., N2_PRESSURE_2)
                    childName = $"{childDto.Name}_{currentSuffix}";
                }
                else
                {
                    // Standard name
                    childName = childDto.Name;
                }

                composite.AddChild(childName, Build(childName, childDto));
                childIndex++;
            }
        }
    }

    private void AddKeySensors(CompositeSensor composite, List<string>? keys)
    {
        if (keys == null) return;

        foreach (var key in keys)
        {
            composite.AddChild(key, new ValueSensor(key));
        }
    }

    private (int Start, int Count) ParseRange(string? range)
    {
        if (string.IsNullOrWhiteSpace(range))
            return (0, 1);

        var parts = range.Split('-');
        if (parts.Length == 2 && int.TryParse(parts[0], out int start) && int.TryParse(parts[1], out int end))
        {
            return (start, end - start + 1);
        }

        return (0, 1);
    }
}