using backend.Configuration;

namespace backend.Services;

public interface ISensorConfigLoader
{
    SensorConfigDto Load();
    SensorConfigDto LoadFromFile(string filePath);
    SensorConfigDto Parse(string json);
    string Serialize(SensorConfigDto config);
}
