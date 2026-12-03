namespace backend.Sensors.Domain;

public sealed record BitFieldSensor(ValueSensor Sensor, BitRange Range);
