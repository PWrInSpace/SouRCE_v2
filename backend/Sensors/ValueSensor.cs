namespace backend.Sensors;

public class ValueSensor : ISensor
{
    public string Name { get; }
    private double _value;

    public ValueSensor(string name)
    {
        Name = name;
    }

    public double GetValue() => _value;

    public void UpdateValue(double newValue)
    {
        _value = newValue;
    }
}
