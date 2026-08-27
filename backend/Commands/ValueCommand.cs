namespace backend.Commands;

public class ValueCommand : ICommand
{
    public string Trigger { get;}
    public string Name { get;}
    public string Description { get;}
    public string CommandType { get;}
    public string Device { get;}
    public string System { get;}
    public string Command { get;}
    public string? Payload { get; set; }
    public bool IsFinal { get;}
    public IReadOnlyList<string> Views { get;} = [];

    public ValueCommand(CommandDTO dto)
    {
        Trigger = dto.Trigger;
        Description = dto.Description;
        CommandType = dto.CommandType;
        Payload = dto.Payload;
        IsFinal = dto.IsFinal;
        Views = dto.Views.AsReadOnly();

        Device = dto.Device;
        System = dto.System;
        Command = dto.Command;
    }
}
