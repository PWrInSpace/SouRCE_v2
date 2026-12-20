export type SensorValue = number

export type SensorSnapshot = Record<string, SensorValue>

export type ConnectionStatus =
  'disconnected' | 'connecting' | 'connected' | 'reconnecting' | 'error'
