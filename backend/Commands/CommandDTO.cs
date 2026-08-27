namespace backend.Commands;

public class CommandDTO
{
    public string Trigger { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CommandType { get; set; }
    public string Device { get; set; }
    public string System { get; set; }
    public string Command { get; set; }
    public string? Payload { get; set; }
    public bool IsFinal { get; set; }
    public List<string> Views { get; set; } = [];

}
