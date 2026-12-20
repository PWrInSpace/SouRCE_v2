using System.Diagnostics.CodeAnalysis;
using backend.Protobuf.Configuration;
using backend.Protobuf.Generated;
using backend.Protobuf.Services;
using Google.Protobuf;

namespace backend.Protobuf.Parsers;

public sealed class ProtobufParser(
    ProtobufOptions options,
    ITelemetryFrameProcessor frameProcessor,
    ILogger<ProtobufParser> logger)
    : LoRaParser<LoRaFrame>(options, logger)
{
    protected override bool TryDecode(ReadOnlySpan<byte> payload, [NotNullWhen(true)] out LoRaFrame? frame)
    {
        try
        {
            LoRaFrame parsed = LoRaFrame.Parser.ParseFrom(payload);
            frameProcessor.Process(parsed);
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
