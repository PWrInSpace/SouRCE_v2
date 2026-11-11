namespace backend.Commands;

public class LoraCommandValue
{
    public string Device { get; set; } = string.Empty;
    public string System { get; set; } = string.Empty;
    public string Command { get; set; } = string.Empty;
    public string? Payload { get; set; }

    public override string  ToString() => $"{Device}:{System}:{Command}";
}
