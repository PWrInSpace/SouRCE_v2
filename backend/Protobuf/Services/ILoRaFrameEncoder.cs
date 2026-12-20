using backend.Protobuf.Generated;

namespace backend.Protobuf.Services;

public interface ILoRaFrameEncoder
{
    byte[] Encode(LoRaFrame frame);
}
