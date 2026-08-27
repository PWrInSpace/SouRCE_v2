namespace backend.Commands;

public interface ICommand
{
     string Trigger { get;}
     string Name { get;}
     string Description { get;}
     string CommandType { get;}
     string Device { get;}
     string System { get;}
     string Command { get;}
     string? Payload { get; set; }
     bool IsFinal { get;}
    IReadOnlyList<string> Views { get;}
}
