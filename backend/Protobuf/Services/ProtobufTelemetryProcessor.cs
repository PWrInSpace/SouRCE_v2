using System.Runtime.InteropServices;
using backend.Protobuf.Generated;
using backend.Sensors.Services;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace backend.Protobuf.Services;

public sealed partial class ProtobufTelemetryProcessor : ITelemetryFrameProcessor
{
    private readonly ISensorRegistry _sensorRegistry;
    private readonly ILogger<ProtobufTelemetryProcessor> _logger;

    public ProtobufTelemetryProcessor(ISensorRegistry sensorRegistry, ILogger<ProtobufTelemetryProcessor> logger)
    {
        ArgumentNullException.ThrowIfNull(sensorRegistry);
        ArgumentNullException.ThrowIfNull(logger);

        _sensorRegistry = sensorRegistry;
        _logger = logger;

        Validate();
    }

    public void Process(LoRaFrame frame)
    {
        ArgumentNullException.ThrowIfNull(frame);

        switch (frame.FrameCase)
        {
            case LoRaFrame.FrameOneofCase.McbFrame:
                ProcessMessage(frame.McbFrame);
                break;
            case LoRaFrame.FrameOneofCase.TanwaFrame:
                ProcessMessage(frame.TanwaFrame);
                break;
            case LoRaFrame.FrameOneofCase.None:
            case LoRaFrame.FrameOneofCase.AppFrame:
            default:
                LogInvalidLoraFrameType(frame.FrameCase);
                break;
        }
    }

    private void ProcessMessage(IMessage message)
    {
        List<(string ProtoKey, double Value)> updates = [];

        foreach (FieldDescriptor field in message.Descriptor.Fields.InFieldNumberOrder())
        {
            if (!field.Accessor.HasValue(message) || !_sensorRegistry.ProtoKeys.Contains(field.Name))
            {
                continue;
            }

            object rawValue = field.Accessor.GetValue(message);
            if (ConvertToDouble(rawValue) is not { } value)
            {
                LogInvalidFieldValue(field.Name, rawValue);
                continue;
            }

            updates.Add((field.Name, value));
        }

        if (updates.Count == 0)
        {
            return;
        }

        try
        {
            _sensorRegistry.ApplyUpdates(CollectionsMarshal.AsSpan(updates));
        }
        catch (ArgumentException ex)
        {
            LogSensorUpdateFailed(message.Descriptor.Name, ex);
        }
    }

    private void Validate()
    {
        HashSet<string> protoKeys = new(_sensorRegistry.ProtoKeys, StringComparer.Ordinal);

        foreach (FieldDescriptor field in MCBFrame.Descriptor.Fields.InFieldNumberOrder())
        {
            if (!protoKeys.Remove(field.Name))
            {
                LogLoRaFrameFieldInvalid(field.Name);
            }
        }

        foreach (FieldDescriptor field in TanwaFrame.Descriptor.Fields.InFieldNumberOrder())
        {
            if (!protoKeys.Remove(field.Name))
            {
                LogLoRaFrameFieldInvalid(field.Name);
            }
        }

        foreach (string protoKey in protoKeys)
        {
            LogSensorFieldInvalid(protoKey);
        }
    }

    private static double? ConvertToDouble(object rawValue) => rawValue switch
    {
        uint u => u,
        int i => i,
        float f when float.IsFinite(f) => f,
        double d when double.IsFinite(d) => d,
        bool b => b ? 1.0 : 0.0,
        _ => null
    };

    [LoggerMessage(LogLevel.Warning, "LoRa frame field {FieldName} doesn't have a registered sensor.")]
    partial void LogLoRaFrameFieldInvalid(string fieldName);

    [LoggerMessage(LogLevel.Warning, "Sensor {ProtoKey} doesn't have a registered LoRa field.")]
    partial void LogSensorFieldInvalid(string protoKey);

    [LoggerMessage(LogLevel.Warning, "Invalid LoRa frame type {LoRaFrameType}")]
    partial void LogInvalidLoraFrameType(LoRaFrame.FrameOneofCase loRaFrameType);

    [LoggerMessage(LogLevel.Warning, "Failed to convert protobuf field {FieldName} with value {RawValue} to double.")]
    partial void LogInvalidFieldValue(string fieldName, object rawValue);

    [LoggerMessage(LogLevel.Error, "Failed to apply sensor updates for frame {FrameName}.")]
    partial void LogSensorUpdateFailed(string frameName, Exception exception);
}
