using System.Collections.ObjectModel;

namespace backend.Sensors;

public class CompositeSensor(string name) : ISensor
{
    public string Name { get; } = name;
    public double Value => double.NaN; // todo pomyśleć czy tu powinien być NaN czy error

    private readonly Dictionary<string, ISensor> _children = new();

    public void AddChild(string key, ISensor sensor)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Sensor key cannot be null or empty.", nameof(key));

        _children[key] = sensor;
    }

    public ISensor GetChild(string key)
    {
        return _children.TryGetValue(key, out var sensor)
            ? sensor
            : throw new KeyNotFoundException($"Child sensor with key '{key}' does not exist in {Name}.");
    }

    public IReadOnlyDictionary<string, ISensor> GetChildren()
    {
        return new ReadOnlyDictionary<string, ISensor>(_children);
    }
}
