namespace backend.Sensors.Domain;

public sealed class ValueSensor : ISensor
{
    public string Name { get; }
    public double Value { get; private set; }

    public ValueSensor(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Sensor name cannot be null or whitespace.", nameof(name));
        }

        Name = name;
    }

    public void UpdateValue(double newValue) => Value = newValue;

    public IEnumerable<ValueSensor> GetValueSensors()
    {
        yield return this;
    }
}
