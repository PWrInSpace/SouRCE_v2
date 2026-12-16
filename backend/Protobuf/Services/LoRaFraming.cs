namespace backend.Protobuf.Services;

internal static class LoRaFraming
{
    public const int SStartByteLength = 1;
    public const int SLengthPrefixLength = 1;
    public const int SChecksumLength = 1;
    public const int SMaxPayloadSize = 252;
    public const int SHeaderLength = SStartByteLength + SLengthPrefixLength;
    public const int SFrameOverhead = SHeaderLength + SChecksumLength;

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
