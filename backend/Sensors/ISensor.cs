namespace backend.Sensors;

public interface ISensor
{
    string Name { get; }
    double GetValue();
}
