using System.Diagnostics.CodeAnalysis;
using backend.Protobuf.Configuration;
using backend.Protobuf.Domain;

namespace backend.Protobuf.Services;

public abstract partial class LoRaParser<T>
{
    private const int BufferCapacity = 1024;

    private readonly byte[] _buffer = new byte[BufferCapacity];
    private readonly long _errorLogThrottleInterval;
    private readonly ILogger _logger;
    private readonly int _maxPayloadSize;
    private readonly byte _startByte;
    private long _checksumErrors;
    private long _framesParsed;

    private int _head;
    private long _invalidLengthErrors;
    private long _payloadParseErrors;
    private int _tail;

    private int UnreadCount => _tail - _head;
    private int FreeSpace => _buffer.Length - _tail;

    protected LoRaParser(ProtobufOptions options, ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(logger);
        options.Validate();

        _startByte = options.StartByte;
        _maxPayloadSize = options.MaxPayloadSize;
        _errorLogThrottleInterval = options.ErrorLogThrottleInterval;
        _logger = logger;
    }

    public LoRaParseStatistics Statistics =>
        new(_framesParsed, _invalidLengthErrors, _checksumErrors, _payloadParseErrors);

    public void ParseIncomingData(ReadOnlySpan<byte> data, ICollection<T> parsedFrames)
    {
        ArgumentNullException.ThrowIfNull(parsedFrames);

        while (!data.IsEmpty)
        {
            if (FreeSpace < data.Length && _head > 0)
            {
                CompactBuffer();
            }

            int bytesToCopy = Math.Min(data.Length, FreeSpace);
            data[..bytesToCopy].CopyTo(_buffer.AsSpan(_tail, bytesToCopy));
            _tail += bytesToCopy;
            data = data[bytesToCopy..];

            ParseBuffer(parsedFrames);
        }
    }

    protected abstract bool TryParsePayload(ReadOnlySpan<byte> payload, [NotNullWhen(true)] out T? frame);

    private void ParseBuffer(ICollection<T> parsedFrames)
    {
        while (UnreadCount >= LoRaFraming.SFrameOverhead)
        {
            ReadOnlySpan<byte> unread = _buffer.AsSpan(_head, UnreadCount);
            int startOffset = unread.IndexOf(_startByte);
            if (startOffset < 0)
            {
                Reset();
                break;
            }

            if (startOffset > 0)
            {
                _head += startOffset;
                continue;
            }

            byte payloadLength = _buffer[_head + LoRaFraming.SStartByteLength];
            if (payloadLength == 0 || payloadLength > _maxPayloadSize)
            {
                _invalidLengthErrors++;
                if (ShouldLogError(_invalidLengthErrors))
                {
                    LogInvalidPayloadLength(payloadLength, _maxPayloadSize, _invalidLengthErrors);
                }

                _head++;
                continue;
            }

            int totalFrameSize = LoRaFraming.SFrameOverhead + payloadLength;
            if (UnreadCount < totalFrameSize)
            {
                break;
            }

            ReadOnlySpan<byte> payload = _buffer.AsSpan(_head + LoRaFraming.SHeaderLength, payloadLength);
            byte expectedChecksum = _buffer[_head + LoRaFraming.SHeaderLength + payloadLength];
            byte calculatedChecksum = LoRaFraming.CalculateChecksum(payload);

            if (calculatedChecksum != expectedChecksum)
            {
                _checksumErrors++;
                if (ShouldLogError(_checksumErrors))
                {
                    LogChecksumMismatch(expectedChecksum, calculatedChecksum, _checksumErrors);
                }

                _head++;
                continue;
            }

            if (!TryParsePayload(payload, out T? frame))
            {
                _payloadParseErrors++;
                if (ShouldLogError(_payloadParseErrors))
                {
                    LogPayloadParseFailed(payloadLength, _payloadParseErrors);
                }

                _head++;
                continue;
            }

            _framesParsed++;
            _head += totalFrameSize;
            parsedFrames.Add(frame);
        }

        if (_head != _tail)
        {
            return;
        }

        _head = 0;
        _tail = 0;
    }

    private void CompactBuffer()
    {
        int unreadCount = UnreadCount;
        if (unreadCount > 0)
        {
            _buffer.AsSpan(_head, unreadCount).CopyTo(_buffer);
        }

        _head = 0;
        _tail = unreadCount;
    }

    private void Reset()
    {
        _head = 0;
        _tail = 0;
    }

    private bool ShouldLogError(long errorCount) => errorCount == 1 || errorCount % _errorLogThrottleInterval == 0;

    [LoggerMessage(LogLevel.Warning,
        "Invalid LoRa payload length {PayloadLength} (allowed 1..{MaxPayloadSize}). Total invalid length errors: {TotalErrors}.")]
    partial void LogInvalidPayloadLength(byte payloadLength, int maxPayloadSize, long totalErrors);

    [LoggerMessage(LogLevel.Warning,
        "LoRa checksum mismatch. Received {ReceivedChecksum}, calculated {CalculatedChecksum}. Total checksum errors: {TotalErrors}.")]
    partial void LogChecksumMismatch(byte receivedChecksum, byte calculatedChecksum, long totalErrors);

    [LoggerMessage(LogLevel.Warning,
        "Failed to decode LoRa payload of length {PayloadLength}. Total payload parse errors: {TotalErrors}.")]
    partial void LogPayloadParseFailed(byte payloadLength, long totalErrors);
}
