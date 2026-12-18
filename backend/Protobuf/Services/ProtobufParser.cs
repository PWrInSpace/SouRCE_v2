using System.Diagnostics.CodeAnalysis;
using backend.Protobuf.Configuration;
using backend.Protobuf.Generated;
using Google.Protobuf;

namespace backend.Protobuf.Services;

public sealed class ProtobufParser(ProtobufOptions options, ILogger<ProtobufParser> logger)
    : LoRaParser<LoRaFrame>(options, logger)
{
    protected override bool TryParsePayload(ReadOnlySpan<byte> payload, [NotNullWhen(true)] out LoRaFrame? frame)
    {
        try
        {
            LoRaFrame parsed = LoRaFrame.Parser.ParseFrom(payload);
            if (parsed.FrameCase == LoRaFrame.FrameOneofCase.None)
            {
                frame = null;
                return false;
            }

            frame = parsed;
            return true;
        }
        catch (InvalidProtocolBufferException)
        {
            frame = null;
            return false;
        }
    }
}
