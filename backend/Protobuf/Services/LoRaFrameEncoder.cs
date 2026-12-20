using backend.Protobuf.Configuration;
using backend.Protobuf.Generated;
using Google.Protobuf;
using Microsoft.Extensions.Options;

namespace backend.Protobuf.Services;

public sealed partial class LoRaFrameEncoder : ILoRaFrameEncoder
{
    private readonly ProtobufOptions _options;
    private readonly ILogger<LoRaFrameEncoder> _logger;

    public LoRaFrameEncoder(IOptions<ProtobufOptions> options, ILogger<LoRaFrameEncoder> logger)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(logger);

        _options = options.Value;
        _logger = logger;

        _options.Validate();
    }

    public byte[] Encode(LoRaFrame frame)
    {
        ArgumentNullException.ThrowIfNull(frame);

        if (frame.FrameCase == LoRaFrame.FrameOneofCase.None)
        {
            throw new ArgumentException("Cannot encode an empty LoRaFrame (FrameCase is None).", nameof(frame));
        }

        byte[] payload = frame.ToByteArray();

        if (payload.Length > _options.MaxPayloadSize)
        {
            LogLoraFramePayloadSizeTooLarge(payload.Length, LoRaFraming.MaxPayloadSize);
            throw new InvalidOperationException(
                $"Encoded LoRaFrame payload ({payload.Length} bytes) exceeds MaxPayloadSize ({_options.MaxPayloadSize}).");
        }

        byte checksum = LoRaFraming.CalculateChecksum(payload);
        byte[] encoded = [_options.StartByte, (byte)payload.Length, .. payload, checksum];

        return encoded;
    }

    [LoggerMessage(LogLevel.Warning, "LoRa frame payload size {PayloadSize} is too large max is {MaxPayloadSize}")]
    partial void LogLoraFramePayloadSizeTooLarge(int payloadSize, int maxPayloadSize);
}
