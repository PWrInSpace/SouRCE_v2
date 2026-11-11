namespace backend.Sensors;

public class ValueSensor(string name) : ISensor
{
    public string Name { get; } = name;

    public double Value { get; private set; }

    public void UpdateValue(double newValue)
    {
        Value = newValue;
    }
}
