using System.Diagnostics.CodeAnalysis;
using backend.SerialPortMonitor.Domain;

namespace backend.SerialPortMonitor.Services;

public sealed partial class SerialPortManager : ISerialPortManager, IDisposable
{
    private static readonly StringComparer s_portNameComparer =
        OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

    private readonly ISerialPortFactory _factory;
    private readonly ILogger<SerialPortManager> _logger;
    private readonly Dictionary<string, IDataProvider<byte, byte[]>> _connections = new(s_portNameComparer);
    private readonly Lock _syncLock = new();
    private bool _disposed;

    public SerialPortManager(ISerialPortFactory factory, ILogger<SerialPortManager> logger)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(logger);

        _factory = factory;
        _logger = logger;
    }

    public IReadOnlyList<string> GetAvailablePorts()
    {
        lock (_syncLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
        }

        return _factory.GetAvailablePorts();
    }

    public IReadOnlyList<string> GetUsedPorts()
    {
        lock (_syncLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            return _connections.Keys.ToArray();
        }
    }

    public IDataProvider<byte, byte[]> Connect(string portName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(portName);

        string normalizedPortName = portName.Trim();

        lock (_syncLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_connections.ContainsKey(normalizedPortName))
            {
                LogPortAlreadyConnected(normalizedPortName);
                throw new InvalidOperationException($"Serial port '{normalizedPortName}' is already connected.");
            }

            IDataProvider<byte, byte[]> provider = _factory.Create(normalizedPortName);
            try
            {
                provider.Open();
            }
            catch (Exception ex)
            {
                LogPortConnectFailed(normalizedPortName, ex);
                provider.Dispose();
                throw;
            }

            _connections[normalizedPortName] = provider;
            LogPortConnected(normalizedPortName);
            return provider;
        }
    }

    public bool Disconnect(string portName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(portName);

        string normalizedPortName = portName.Trim();
        IDataProvider<byte, byte[]>? provider;

        lock (_syncLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (!_connections.Remove(normalizedPortName, out provider))
            {
                return false;
            }
        }

        DisposeProviderSafely(normalizedPortName, provider);
        LogPortDisconnected(normalizedPortName);
        return true;
    }

    public void DisconnectAll()
    {
        KeyValuePair<string, IDataProvider<byte, byte[]>>[] snapshot;

        lock (_syncLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            snapshot = _connections.ToArray();
            _connections.Clear();
        }

        foreach (KeyValuePair<string, IDataProvider<byte, byte[]>> entry in snapshot)
        {
            DisposeProviderSafely(entry.Key, entry.Value);
            LogPortDisconnected(entry.Key);
        }
    }

    public bool TryGetConnection(string portName, [NotNullWhen(true)] out IDataProvider<byte, byte[]>? connection)
    {
        lock (_syncLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (string.IsNullOrWhiteSpace(portName))
            {
                connection = null;
                return false;
            }

            return _connections.TryGetValue(portName.Trim(), out connection);
        }
    }

    public void Dispose()
    {
        KeyValuePair<string, IDataProvider<byte, byte[]>>[] snapshot;

        lock (_syncLock)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            snapshot = _connections.ToArray();
            _connections.Clear();
        }

        foreach (KeyValuePair<string, IDataProvider<byte, byte[]>> entry in snapshot)
        {
            DisposeProviderSafely(entry.Key, entry.Value);
        }
    }

    private void DisposeProviderSafely(string portName, IDataProvider<byte, byte[]> provider)
    {
        try
        {
            provider.Dispose();
        }
        catch (Exception ex)
        {
            LogPortDisposeError(portName, ex);
        }
    }

    [LoggerMessage(LogLevel.Information, "Connected to serial port {PortName}.")]
    partial void LogPortConnected(string portName);

    [LoggerMessage(LogLevel.Warning, "Serial port {PortName} is already connected.")]
    partial void LogPortAlreadyConnected(string portName);

    [LoggerMessage(LogLevel.Error, "Failed to connect to serial port {PortName}.")]
    partial void LogPortConnectFailed(string portName, Exception exception);

    [LoggerMessage(LogLevel.Information, "Disconnected from serial port {PortName}.")]
    partial void LogPortDisconnected(string portName);

    [LoggerMessage(LogLevel.Error, "Error while disposing serial port {PortName}.")]
    partial void LogPortDisposeError(string portName, Exception exception);
}
