using System;
using System.Collections.Generic;
using backend.Sensors;
using Microsoft.Extensions.DependencyInjection;

namespace backend.Extensions;

public static class SensorLoggerExtensions
{
    public static WebApplication LogSensorDebug(this WebApplication app)
    {
        var sensors = app.Services.GetRequiredService<IReadOnlyDictionary<string, ISensor>>();

        Console.WriteLine("\n--- ROZPOCZYNAM DEBUGOWANIE DRZEWA SENSORÓW ---");

        void LogNode(string key, ISensor sensor, string indent, bool isLast)
        {
            string marker = isLast ? "└── " : "├── ";
            string line = indent + marker + key;

            Console.WriteLine($"{line,-55} | {sensor.GetType().Name,-15} | Wartość: {sensor.GetValue()}");

            if (sensor is CompositeSensor composite)
            {
                var children = new List<KeyValuePair<string, ISensor>>(composite.GetChildren());
                for (int i = 0; i < children.Count; i++)
                {
                    bool last = (i == children.Count - 1);
                    string childIndent = indent + (isLast ? "    " : "│   ");
                    LogNode(children[i].Key, children[i].Value, childIndent, last);
                }
            }
        }

        var mainKeys = new List<KeyValuePair<string, ISensor>>(sensors);
        for (int i = 0; i < mainKeys.Count; i++)
        {
            LogNode(mainKeys[i].Key, mainKeys[i].Value, "", i == mainKeys.Count - 1);
        }

        Console.WriteLine($"--- PODSUMOWANIE: Łącznie {sensors.Count} głównych obiektów ---\n");

        return app;
    }
}
