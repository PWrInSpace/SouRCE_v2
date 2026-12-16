namespace backend.Protobuf.Services;

internal static class LoRaFraming
{
    public const int StartByteLength = 1;
    public const int LengthPrefixLength = 1;
    public const int ChecksumLength = 1;
    public const int MaxPayloadSize = 252;
    public const int HeaderLength = StartByteLength + LengthPrefixLength;
    public const int FrameOverhead = HeaderLength + ChecksumLength;

    public static byte CalculateChecksum(ReadOnlySpan<byte> payload)
    {
        byte checksum = 0;
        foreach (byte b in payload)
        {
            unchecked
            {
                checksum += b;
            }
        }

        return checksum;
    }
}
