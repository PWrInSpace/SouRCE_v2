namespace backend;

public interface IDataParser<out T>
{
    void ParseIncomingData(byte[] data);

    public event Action<T> DataParsed;
}
