namespace backend.Sensors.Domain;

public interface ISensor
{
    void UpdateValue(double newValue);
    IEnumerable<ValueSensor> GetValueSensors();
}
