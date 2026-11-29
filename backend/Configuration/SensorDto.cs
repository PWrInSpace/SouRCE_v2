using System.Text.Json.Serialization;

namespace backend.Configuration;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(ValueSensorDto), "value")]
[JsonDerivedType(typeof(CompositeSensorDto), "composite")]
public abstract record SensorDto;
