using System.Text.Json.Serialization;

namespace backend.Sensors.Configuration;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(ValueSensorDto), "value")]
[JsonDerivedType(typeof(CompositeSensorDto), "composite")]
public abstract record SensorDto;
