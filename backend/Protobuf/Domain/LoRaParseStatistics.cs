namespace backend.Protobuf.Domain;

public readonly record struct LoRaParseStatistics(
    long FramesParsed,
    long InvalidLengthErrors,
    long ChecksumErrors,
    long PayloadParseErrors);
