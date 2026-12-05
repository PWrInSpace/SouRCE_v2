using System.IO.Ports;

namespace backend.SerialPortMonitor.Configuration;

public sealed class SerialPortOptions
{
    public const string SectionName = "SerialPort";

    public int BaudRate { get; set; } = 115200;
    public int ChannelCapacity { get; set; } = 16384;
    public int ReadBufferSize { get; set; } = 1024;
    public int WriteTimeoutMs { get; set; } = 1000;

    public void Validate()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(BaudRate);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ChannelCapacity);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ReadBufferSize);

        if (WriteTimeoutMs <= 0 && WriteTimeoutMs != SerialPort.InfiniteTimeout)
        {
            throw new ArgumentOutOfRangeException(
                nameof(WriteTimeoutMs),
                "WriteTimeoutMs must be positive or InfiniteTimeout.");
        }
    }
}
