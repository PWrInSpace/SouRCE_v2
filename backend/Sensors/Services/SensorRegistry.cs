using System.Collections.ObjectModel;
using backend.Sensors.Configuration;
using backend.Sensors.Domain;

namespace backend.Sensors.Services;

public sealed class SensorRegistry : ISensorRegistry
{
    public IReadOnlyDictionary<string, ISensor> SensorsByProtoKey { get; }
    public IReadOnlyList<ValueSensor> ValueSensors { get; }

    public SensorRegistry(SensorConfigDto config, SensorFactory factory)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(config.Sensors);
        ArgumentNullException.ThrowIfNull(factory);

        Dictionary<string, ISensor> byProtoKey = new(StringComparer.Ordinal);
        List<ValueSensor> valueSensors = [];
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
            }
        }

        SensorsByProtoKey = new ReadOnlyDictionary<string, ISensor>(byProtoKey);
        ValueSensors = valueSensors.AsReadOnly();
    }

    public IReadOnlyDictionary<string, double> GetSnapshot() =>
        ValueSensors.ToDictionary(sensor => sensor.Name, sensor => sensor.Value);
}
