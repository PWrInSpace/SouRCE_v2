namespace backend.Sensors.Services;

public interface ISensorRegistry
{
    IReadOnlySet<string> ProtoKeys { get; }
    IReadOnlyList<string> SensorNames { get; }
    void ApplyUpdates(ReadOnlySpan<(string ProtoKey, double Value)> updates);
    IReadOnlyDictionary<string, double> GetSnapshot();
}
