using Protobuf.Lora.Frames;

namespace backend.Protobuf;

public class ProtobufParser(byte startByte1, ILogger<ProtobufParser> logger) : LoRaParser<LoRaFrame>(startByte1, logger)
{
    protected override LoRaFrame ParsePayload(byte[] payload)
    {
        return LoRaFrame.Parser.ParseFrom(payload);
    }
}
