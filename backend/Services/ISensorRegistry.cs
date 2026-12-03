using backend.Sensors;

namespace backend.Services;

public interface ISensorRegistry
{
    IReadOnlyDictionary<string, ISensor> SensorsByProtoKey { get; }
    IReadOnlyList<ValueSensor> ValueSensors { get; }
    IReadOnlyDictionary<string, double> GetSnapshot();
}
