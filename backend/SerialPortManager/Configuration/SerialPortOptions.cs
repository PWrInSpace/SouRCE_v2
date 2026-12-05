namespace backend.SerialPortManager.Configuration;

public sealed class SerialPortOptions
{
    public const string SectionName = "SerialPort";

    public SerialPortSettings DefaultSetting { get; set; } = new();
}
