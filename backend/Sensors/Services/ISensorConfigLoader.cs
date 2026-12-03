using backend.Sensors.Configuration;

namespace backend.Sensors.Services;

public interface ISensorConfigLoader
{
    SensorConfigDto Load();
    SensorConfigDto LoadFromFile(string filePath);
    SensorConfigDto Parse(string json);
    string Serialize(SensorConfigDto config);
}
