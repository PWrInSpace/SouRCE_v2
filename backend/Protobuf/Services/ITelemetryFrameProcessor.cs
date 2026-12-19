using backend.Protobuf.Generated;

namespace backend.Protobuf.Services;

public interface ITelemetryFrameProcessor
{
    void Process(LoRaFrame frame);
}
