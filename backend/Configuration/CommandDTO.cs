namespace backend.Configuration;
using backend.Commands;
public class CommandDTO
{
    public string Trigger { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? CommandType { get; set; } = string.Empty;
    public bool IsFinal { get; set; }

    public LoraCommandValue? Value { get; set; }

}

