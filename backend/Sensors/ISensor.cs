namespace backend.Sensors;

public interface ISensor
{
    void UpdateValue(double newValue);
    IEnumerable<ValueSensor> GetValueSensors();
}
