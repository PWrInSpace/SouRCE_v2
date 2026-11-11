using System.Text.Json;
using backend.Commands;
using backend.Configuration;

namespace backend.Extensions;

public static class CommandSetupExtension
{
    public static IServiceCollection AddCommandsInfrastructure(this IServiceCollection services,
        IConfiguration configuration)
    {
        var factory = new CommandFactory();
        var manager = new CommandManager();

        var commandDtos = configuration.GetSection("Commands").Get<List<CommandDTO>>();

        if (commandDtos != null)
        {
            foreach (var dto in commandDtos)
            {
                var command = factory.Build(dto);
                manager.Register(command);
            }
        }

        services.AddSingleton<CommandFactory>(factory);
        services.AddSingleton<ICommandManager>(manager);

        return services;
    }
}
