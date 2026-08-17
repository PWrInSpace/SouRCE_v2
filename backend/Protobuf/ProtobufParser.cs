using Protobuf.Lora.Frames;

namespace backend.Protobuf;

public class ProtobufParser(byte startByte1, byte startByte2, ILogger<ProtobufParser> logger) : IDataParser<LoRaFrame>
{
    private readonly List<byte> _buffer = [];
    private const int MessageLengthPrefixLen = 2;
    private const int MessageCrcSuffixLen = 1;
    private const int MaxPayloadSize = 255 - MessageLengthPrefixLen - MessageCrcSuffixLen - 2;

    private void AddByte(byte[] newBytes)
    {
        _buffer.AddRange(newBytes);
        ParseBuffer();
    }

    private void ParseBuffer()
    {
        while (_buffer.Count >= MessageLengthPrefixLen + MessageCrcSuffixLen + 2)
        {
            if (_buffer[0] != startByte1 || _buffer[1] != startByte2)
            {
                _buffer.RemoveAt(0);
                continue;
            }

            ushort payloadLength = BitConverter.ToUInt16([.. _buffer], 2);
            if (payloadLength > MaxPayloadSize)
            {
                logger.LogError("Payload length is too large, size: {payloadLength}.",  payloadLength);
                _buffer.RemoveRange(0, 2 + MessageLengthPrefixLen); // removing start bytes and len byte
                continue;
            }

            if (2 + MessageLengthPrefixLen + payloadLength + MessageCrcSuffixLen > _buffer.Count)
            {
                logger.LogWarning("Buffer doesn't contain whole message. Is {CurrentBufferSize}, should be {CurrentSize}.", _buffer.Count, 2 + MessageLengthPrefixLen + payloadLength + MessageCrcSuffixLen);
                break;
            }

            List<byte> payload = _buffer.GetRange(2 + MessageLengthPrefixLen, payloadLength);

            byte crc = _buffer[2 +  MessageLengthPrefixLen + payloadLength];
            if (CalculateCrc(payload) != crc)
            {
                logger.LogError("CRC mismatch. Is {CRC}, should be {CalculatedCRC}.", crc, CalculateCrc(payload));
                _buffer.RemoveRange(0, 2 + MessageLengthPrefixLen + payloadLength + MessageCrcSuffixLen);
                continue;
            }

            LoRaFrame frame = ParsePayload(payload);
            _buffer.RemoveRange(0, 2 + MessageLengthPrefixLen + payloadLength + MessageCrcSuffixLen);
            DataParsed?.Invoke(frame);
        }
    }

    private static byte CalculateCrc(List<byte> payload)
    {
        return payload.Aggregate<byte, byte>(0, (current, t) => (byte)(current + t));
    }

    private static LoRaFrame ParsePayload(List<byte> payload)
    {
        return LoRaFrame.Parser.ParseFrom(payload.ToArray());
    }

    public void ParseIncomingData(byte[] data)
    {
        AddByte(data);
    }

    public event Action<LoRaFrame>? DataParsed;
}
