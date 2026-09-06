using System.Collections.Generic;
using backend.Sensors;

namespace backend.Extensions;

public static class SensorSerializationExtensions
{
    public static Dictionary<string, double> ToFlatState(this IReadOnlyDictionary<string, ISensor> sensors)
    {
        var flatState = new Dictionary<string, double>();

        void Traverse(ISensor sensor)
        {
            if (sensor is CompositeSensor composite)
            {
                foreach (var child in composite.GetChildren().Values)
                {
                    Traverse(child);
                }
            }
            else
            {
                flatState[sensor.Name] = sensor.Value;
            }
        }

        foreach (var rootSensor in sensors.Values)
        {
            Traverse(rootSensor);
        }

        return flatState;
    }
}