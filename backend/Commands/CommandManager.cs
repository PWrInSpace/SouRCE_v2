namespace backend.Commands;

public interface ICommandManager
{
    IReadOnlyList<ICommand> CommandsList { get; }
    ICommand GetByTrigger(string trigger);
    void Register(ICommand command);
}

public class CommandManager : ICommandManager
{
    private readonly Dictionary<string, ICommand> _commands = new(StringComparer.OrdinalIgnoreCase);
    public IReadOnlyList<ICommand> CommandsList => _commands.Values.ToList().AsReadOnly();

    public void Register(ICommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        _commands[command.Trigger] = command;
    }

    public ICommand GetByTrigger(string trigger)
    {
        if (_commands.TryGetValue(trigger, out var command))
        {
            return command;
        }
        throw  new KeyNotFoundException($"Command with trigger '{trigger}' not found");
    }
}
