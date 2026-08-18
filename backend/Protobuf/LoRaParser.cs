namespace backend.Protobuf;

public abstract class LoRaParser<T>(byte startByte, ILogger logger) : IDataParser<T>
{
    private readonly List<byte> _buffer = [];
    private const int StartBytesLen = 1;
    private const int MessageLengthPrefixLen = 1;
    private const int MessageCrcSuffixLen = 1;
    private const int MaxPayloadSize = 255 - MessageLengthPrefixLen - MessageCrcSuffixLen - StartBytesLen;

    public event Action<T>? DataParsed;

    public void ParseIncomingData(byte[] data)
    {
        _buffer.AddRange(data);
        ParseBuffer();
    }

    private void ParseBuffer()
    {
        while (_buffer.Count >= StartBytesLen + MessageLengthPrefixLen + MessageCrcSuffixLen)
        {
            if (_buffer[0] != startByte)
            {
                _buffer.RemoveAt(0);
                continue;
            }

            byte payloadLength = _buffer[StartBytesLen];

            if (payloadLength > MaxPayloadSize)
            {
                logger.LogError("Payload length is too large, size: {payloadLength}.", payloadLength);
                _buffer.RemoveAt(0);
                continue;
            }

            int totalMessageSize = StartBytesLen + MessageLengthPrefixLen + payloadLength + MessageCrcSuffixLen;

            if (_buffer.Count < totalMessageSize)
            {
                // Message is incomplete, we're waiting for more data to arrive
                break;
            }

            byte[] payload = new byte[payloadLength];
            _buffer.CopyTo(StartBytesLen + MessageLengthPrefixLen, payload, 0, payloadLength);

            byte checksum = _buffer[StartBytesLen + MessageLengthPrefixLen + payloadLength];
            byte calculatedChecksum = CalculateChecksum(payload);

            if (calculatedChecksum != checksum)
            {
                logger.LogError("Checksum mismatch. Is {CRC}, should be {CalculatedCRC}.", checksum, calculatedChecksum);
                _buffer.RemoveAt(0);
                continue;
            }

            T frame = ParsePayload(payload);
            _buffer.RemoveRange(0, totalMessageSize);
            DataParsed?.Invoke(frame);
        }
    }

    private static byte CalculateChecksum(byte[] payload)
    {
        byte checksum = 0;
        foreach (byte b in payload)
        {
            checksum += b;
        }
        return checksum;
    }

    protected abstract T ParsePayload(byte[] payload);
}
