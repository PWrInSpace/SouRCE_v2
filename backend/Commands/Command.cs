namespace backend.Commands;

public class Command : ICommand
{
    public string Trigger { get;}
    public string Name { get;}
    public string Description { get;}
    public bool IsFinal { get;}
    public LoraCommandValue? Value { get;}


    public Command(CommandDTO dto)
    {
        ArgumentNullException.ThrowIfNull(dto.Value, nameof(dto.Value));

        Trigger = dto.Trigger;
        Name = dto.Name;
        Description = dto.Description;
        IsFinal = dto.IsFinal;
        Value = dto.Value;
    }
}
