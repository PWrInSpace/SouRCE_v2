namespace backend.Commands;

public class CommandInvoker
{
    private readonly Dictionary<string, ICommand> _commands = new(StringComparer.OrdinalIgnoreCase);

    public void RegisterCommand(ICommand command)
    {
        _commands[command.Trigger] = command;
    }

    public ICommand GetCommand(string trigger)
    {
        if (_commands.TryGetValue(trigger, out var command))
        {
            return command;
        }
        throw new KeyNotFoundException($"Command with trigger '{trigger}' not found");
    }

    public IEnumerable<ICommand> GetAllCommands() => _commands.Values;
}
