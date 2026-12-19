using backend.Protobuf.Configuration;
using backend.Protobuf.Generated;
using Google.Protobuf;

namespace backend.Protobuf.Services;

public sealed partial class LoRaFrameEncoder(ProtobufOptions options, ILogger<LoRaFrameEncoder> logger) : ILoRaFrameEncoder
{
    public byte[] Encode(LoRaFrame frame)
    {
        ArgumentNullException.ThrowIfNull(frame);

        byte[] payload = frame.ToByteArray();

        if (payload.Length > LoRaFraming.MaxPayloadSize)
        {
            LogLoraFramePayloadSizeTooLarge(payload.Length, LoRaFraming.MaxPayloadSize);
            //todo tutaj musi być rzucony error o za dużym payloadzie
        }

        byte checksum = LoRaFraming.CalculateChecksum(payload);
        byte[] encoded = [options.StartByte, (byte)payload.Length, ..payload, checksum];

        return encoded;
    }

    [LoggerMessage(LogLevel.Warning, "LoRa frame payload size {PayloadSize} is too large max is {MaxPayloadSize}")]
    partial void LogLoraFramePayloadSizeTooLarge(int payloadSize, int maxPayloadSize);
}
