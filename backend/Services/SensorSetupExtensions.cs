using backend.Configuration;
using backend.Sensors;

namespace backend.Services;

public static class SensorSetupExtensions
{
    public static IServiceCollection AddSensorsInfrastructure(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<SensorOptions>(configuration.GetSection(SensorOptions.SectionName));
        services.AddSingleton<SensorFactory>();
        services.AddSingleton<ISensorConfigLoader, SensorConfigLoader>();
        services.AddSingleton<ISensorRegistry>(sp =>
        {
            ISensorConfigLoader loader = sp.GetRequiredService<ISensorConfigLoader>();
            SensorFactory factory = sp.GetRequiredService<SensorFactory>();
            SensorConfigDto config = loader.Load();

            return new SensorRegistry(config, factory);
        });

        return services;
    }
}
