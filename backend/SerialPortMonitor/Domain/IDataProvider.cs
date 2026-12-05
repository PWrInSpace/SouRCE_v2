using System.Threading.Channels;

namespace backend.SerialPortMonitor.Domain;

public interface IDataProvider<TReceive, in TSend> : IDisposable
{
    ChannelReader<TReceive> MessageChannel { get; }
    bool IsOpen { get; }

    void Open();
    void Close();
    void Write(TSend message);
}
