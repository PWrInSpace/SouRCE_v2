using System.Collections.ObjectModel;
using backend.Sensors.Configuration;
using backend.Sensors.Domain;

namespace backend.Sensors.Services;

public sealed class SensorRegistry : ISensorRegistry
{
    private readonly Lock _stateLock = new();
    private readonly Dictionary<string, ISensor> _sensorsByProtoKey;
    private readonly ValueSensor[] _valueSensors;

    public IReadOnlySet<string> ProtoKeys { get; }
    public IReadOnlyList<string> SensorNames { get; }

    public SensorRegistry(SensorConfigDto config, SensorFactory factory)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(config.Sensors);
        ArgumentNullException.ThrowIfNull(factory);

        Dictionary<string, ISensor> byProtoKey = new(StringComparer.Ordinal);
        List<ValueSensor> valueSensors = [];
        List<string> sensorNames = [];
        HashSet<string> seenNames = new(StringComparer.Ordinal);

        foreach ((string protoKey, SensorDto dto) in config.Sensors)
        {
            if (string.IsNullOrWhiteSpace(protoKey))
            {
                throw new ArgumentException("Protobuf sensor key cannot be null or whitespace.", nameof(config));
            }

            if (dto is null)
            {
                throw new ArgumentException(
                    $"Sensor definition for key '{protoKey}' cannot be null.",
                    nameof(config));
            }

            ISensor sensor = factory.Build(dto);
            byProtoKey.Add(protoKey, sensor);

            foreach (ValueSensor leaf in sensor.GetValueSensors())
            {
                if (!seenNames.Add(leaf.Name))
                {
                    throw new InvalidOperationException(
                        $"Duplicate sensor name '{leaf.Name}' found while registering '{protoKey}'.");
                }

                valueSensors.Add(leaf);
                sensorNames.Add(leaf.Name);
            }
        }

        _sensorsByProtoKey = byProtoKey;
        _valueSensors = [.. valueSensors];
        ProtoKeys = new ReadOnlySet<string>(new HashSet<string>(byProtoKey.Keys, StringComparer.Ordinal));
        SensorNames = sensorNames.AsReadOnly();
    }

    public void ApplyUpdates(ReadOnlySpan<(string ProtoKey, double Value)> updates)
    {
        if (updates.IsEmpty)
        {
            return;
        }

        (ISensor Sensor, double Value)[] resolved = new (ISensor Sensor, double Value)[updates.Length];
        for (int i = 0; i < updates.Length; i++)
        {
            (string protoKey, double value) = updates[i];
            if (string.IsNullOrWhiteSpace(protoKey))
            {
                throw new ArgumentException("Protobuf sensor key cannot be null or whitespace.", nameof(updates));
            }

            if (!_sensorsByProtoKey.TryGetValue(protoKey, out ISensor? sensor))
            {
                throw new KeyNotFoundException($"Sensor with protobuf key '{protoKey}' is not registered.");
            }

            if (sensor is CompositeSensor)
            {
                CompositeSensor.ValidateValue(value);
            }

            resolved[i] = (sensor, value);
        }

        lock (_stateLock)
        {
            foreach ((ISensor sensor, double value) in resolved)
            {
                sensor.UpdateValue(value);
            }
        }
    }

    public IReadOnlyDictionary<string, double> GetSnapshot()
    {
        lock (_stateLock)
        {
            Dictionary<string, double> snapshot = new(_valueSensors.Length, StringComparer.Ordinal);
            foreach (ValueSensor sensor in _valueSensors)
            {
                snapshot.Add(sensor.Name, sensor.Value);
            }

            return snapshot;
        }
    }
}
