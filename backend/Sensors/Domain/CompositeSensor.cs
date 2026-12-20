namespace backend.Sensors.Domain;

public sealed class CompositeSensor : ISensor
{
    private readonly List<BitFieldSensor> _children;

    public IReadOnlyList<BitFieldSensor> Children => _children;

    public CompositeSensor(IEnumerable<BitFieldSensor> children)
    {
        ArgumentNullException.ThrowIfNull(children);

        List<BitFieldSensor> childList = [.. children];
        if (childList.Count == 0)
        {
            throw new ArgumentException("CompositeSensor must contain at least one child sensor.", nameof(children));
        }

        ValidateChildren(childList);
        _children = childList;
    }

    public void UpdateValue(double newValue)
    {
        ValidateValue(newValue);
        UpdateValue((uint)newValue);
    }

    public IEnumerable<ValueSensor> GetValueSensors() => _children.Select(child => child.Sensor);

    public static void ValidateValue(double newValue)
    {
        if (!double.IsFinite(newValue) || newValue < uint.MinValue || newValue > uint.MaxValue ||
            !double.IsInteger(newValue))
        {
            throw new ArgumentOutOfRangeException(
                nameof(newValue),
                newValue,
                "CompositeSensor requires an exact 32-bit unsigned integer (fixed32) value.");
        }
    }

    private void UpdateValue(uint rawValue)
    {
        foreach (BitFieldSensor child in _children)
        {
            uint extractedValue = child.Range.Extract(rawValue);
            child.Sensor.UpdateValue(extractedValue);
        }
    }

    private static void ValidateChildren(IReadOnlyList<BitFieldSensor> children)
    {
        foreach (BitFieldSensor child in children)
        {
            ArgumentNullException.ThrowIfNull(child);
            ArgumentNullException.ThrowIfNull(child.Sensor);
        }

        HashSet<string> seenNames = new(StringComparer.Ordinal);

        for (int i = 0; i < children.Count; i++)
        {
            BitFieldSensor current = children[i];

            if (!seenNames.Add(current.Sensor.Name))
            {
                throw new ArgumentException($"Duplicate child sensor name '{current.Sensor.Name}'.", nameof(children));
            }

            for (int j = i + 1; j < children.Count; j++)
            {
                BitFieldSensor other = children[j];
                if (current.Range.Overlaps(other.Range))
                {
                    throw new ArgumentException(
                        $"Bit ranges overlap between '{current.Sensor.Name}' ({current.Range}) " +
                        $"and '{other.Sensor.Name}' ({other.Range}).", nameof(children));
                }
            }
        }
    }
}
