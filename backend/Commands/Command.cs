namespace backend.Commands;
using backend.Configuration;

public class Command<T> : ICommand<T>
{
    public string Trigger { get;}
    public string Description { get;}
    public string? CommandType { get;}
    public bool IsFinal { get;}
    public T Value { get;}

    object ICommand.Value => Value;

    public Command(CommandDTO dto, T value)
    {
        ArgumentNullException.ThrowIfNull(value, nameof(value));

        Trigger = dto.Trigger;
        Description = dto.Description;
        CommandType = dto.CommandType;
        IsFinal = dto.IsFinal;
        Value = value;
    }
}
