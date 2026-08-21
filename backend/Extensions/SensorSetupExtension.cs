using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using backend.Configuration;
using backend.Sensors;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace backend.Extensions;

public static class SensorSetupExtensions
{
    public static IServiceCollection AddSensorsInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var factory = new SensorFactory();
        var sensors = new Dictionary<string, ISensor>();

        string jsonContent = File.ReadAllText("SensorConfig.json");
        
        var options = new JsonSerializerOptions 
        { 
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip
        };

        var root = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, SensorDto>>>(jsonContent, options);

        if (root != null && root.TryGetValue("sensors", out var sensorDtos))
        {
            foreach (var (key, dto) in sensorDtos)
            {
                sensors[key] = factory.Build(key, dto);
            }
        }

        services.AddSingleton<IReadOnlyDictionary<string, ISensor>>(sensors);
        services.AddSingleton<SensorFactory>(factory);

        return services;
    }
}