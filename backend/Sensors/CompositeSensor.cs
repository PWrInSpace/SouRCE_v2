using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace backend.Sensors;

public class CompositeSensor : ISensor
{
    public string Name { get; }

    private readonly Dictionary<string, ISensor> _children = new();

    public CompositeSensor(string name)
    {
        Name = name;
    }

    public void AddChild(string key, ISensor sensor)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Sensor key cannot be null or empty.", nameof(key));

        _children[key] = sensor;
    }

    public ISensor GetChild(string key)
    {
        if (_children.TryGetValue(key, out var sensor))
        {
            return sensor;
        }
        throw new KeyNotFoundException($"Child sensor with key '{key}' does not exist in {Name}.");
    }

    public IReadOnlyDictionary<string, ISensor> GetChildren()
    {
        return new ReadOnlyDictionary<string, ISensor>(_children);
    }

    public double GetValue()
    {
        return double.NaN;
    }
}
