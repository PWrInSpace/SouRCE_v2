using Protobuf.Lora.Frames;

namespace backend.Protobuf;

public class ProtobufParser(byte startByte1, byte startByte2, ILogger<ProtobufParser> logger) : LoRaParser<LoRaFrame>(startByte1, startByte2, logger)
{
    protected override LoRaFrame ParsePayload(List<byte> payload)
    {
        return LoRaFrame.Parser.ParseFrom(payload.ToArray());
    }
}
