using backend.Commands;
using Microsoft.Extensions.DependencyInjection;

namespace backend.Extensions;

public static class CommandLoggerExtension
{
    public static WebApplication LogCommandsDebug(this WebApplication app)
    {
        var manager = app.Services.GetRequiredService<ICommandManager>();

        Console.WriteLine("\n--- DEBUGGIN LIST OF COMMANDS ---");
        Console.WriteLine($"{"TRIGGER",-18} | {"NAME",-15} | {"TYPE",-10} | {"FINAL",-6} | {"TARGET (DEV/SYS/CMD)",-25}");
        Console.WriteLine(new string('-', 85));

        foreach (var cmd in manager.CommandsList)
        {
            Console.WriteLine($"{cmd.Trigger,-18} | {cmd.Description,-15} | {cmd.CommandType,-10} | {cmd.IsFinal,-6} | {cmd.Value,-25}");
        }

        Console.WriteLine($"--- LOGGED {manager.CommandsList.Count} COMMANDS ---\n");

        return app;
    }
}
