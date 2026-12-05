using System.IO.Ports;

namespace backend.SerialPortMonitor.Configuration;

public record SerialPortSettings
{
    public int BaudRate { get; init; } = 115200;
    public Parity Parity { get; init; } = Parity.None;
    public int DataBits { get; init; } = 8;
    public StopBits StopBits { get; init; } = StopBits.One;
    public Handshake Handshake { get; init; } = Handshake.None;
    public bool DtrEnable { get; init; }
    public bool RtsEnable { get; init; }
    public int WriteTimeoutMs { get; init; } = 1000;
    public int ChannelCapacity { get; init; } = 16384;
    public int ReadBufferSize { get; init; } = 1024;

    public void Validate()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(BaudRate);
        ArgumentOutOfRangeException.ThrowIfLessThan(DataBits, 5);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(DataBits, 8);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ChannelCapacity);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ReadBufferSize);

        if (WriteTimeoutMs <= 0 && WriteTimeoutMs != SerialPort.InfiniteTimeout)
        {
            throw new ArgumentOutOfRangeException(nameof(WriteTimeoutMs),
                "WriteTimeoutMs must be positive or InfiniteTimeout.");
        }
    }
}
