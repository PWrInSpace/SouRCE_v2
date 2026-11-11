namespace backend.Commands;

public interface ICommandManager
{
    IReadOnlyList<ICommand> CommandsList { get; }
    ICommand GetByTrigger(string trigger);
    bool TryGetByTrigger(string trigger, out ICommand? command);
    void Register(ICommand command);
}

public class CommandManager : ICommandManager
{
    private readonly Dictionary<string, ICommand> _commands = new(StringComparer.OrdinalIgnoreCase);
    public IReadOnlyList<ICommand> CommandsList => _commands.Values.ToList().AsReadOnly();

    public void Register(ICommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        string key = string.IsNullOrEmpty(command.CommandType)
            ? command.Trigger
            : $"{command.Trigger}_{command.CommandType}";

        _commands[key] = command;
    }

    public ICommand GetByTrigger(string trigger)
    {
        if (_commands.TryGetValue(trigger, out var command))
        {
            return command;
        }
        throw  new KeyNotFoundException($"Command with trigger '{trigger}' not found");
    }

    public bool TryGetByTrigger(string trigger, out ICommand? command)
    {
        return _commands.TryGetValue(trigger, out command);
    }
}
