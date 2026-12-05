using backend.SerialPortMonitor.Configuration;
using backend.SerialPortMonitor.Services;

namespace backend.SerialPortMonitor;

public static class SerialPortServiceCollectionExtensions
{
    public static IServiceCollection AddSerialPortInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<SerialPortOptions>(configuration.GetSection(SerialPortOptions.SectionName));
        services.AddSingleton<ISerialPortFactory, SerialPortFactory>();
        services.AddSingleton<ISerialPortManager, SerialPortManager>();

        return services;
    }
}
