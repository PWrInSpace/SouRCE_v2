namespace backend.Protobuf.Configuration;

public sealed class ProtobufOptions
{
    public const string SectionName = "Protobuf";

    public byte StartByte { get; set; } = 0x32;
    public int MaxPayloadSize { get; set; } = 252;
    public long ErrorLogThrottleInterval { get; set; } = 100;

    public void Validate()
    {
        ArgumentOutOfRangeException.ThrowIfNegative(StartByte);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(MaxPayloadSize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(252, MaxPayloadSize);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ErrorLogThrottleInterval);
    }
}
