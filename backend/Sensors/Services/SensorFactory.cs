using backend.Sensors.Configuration;
using backend.Sensors.Domain;

namespace backend.Sensors.Services;

public sealed class SensorFactory
{
    public ISensor Build(SensorDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return dto switch
        {
            ValueSensorDto valueDto => new ValueSensor(valueDto.Name),
            CompositeSensorDto compositeDto => BuildComposite(compositeDto),
            _ => throw new NotSupportedException($"Unsupported sensor DTO type: {dto.GetType().Name}.")
        };
    }

    private static CompositeSensor BuildComposite(CompositeSensorDto dto)
    {
        List<BitFieldSensor> children =
        [
            .. dto.Children
                .Select(childDto => new BitFieldSensor(
                    new ValueSensor(childDto.Name),
                    BitRange.Parse(childDto.Range)))
        ];
        return new CompositeSensor(children);
    }
}
