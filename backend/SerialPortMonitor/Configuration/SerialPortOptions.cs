namespace backend.SerialPortMonitor.Configuration;

public sealed class SerialPortOptions
{
    public const string SectionName = "SerialPort";

    public SerialPortSettings DefaultSettings { get; set; } = new();
}
