export interface BaseWidgetConfig {
  type: string
  label?: string
}

export interface SensorWidgetConfig extends BaseWidgetConfig {
  sensorId: string
}

export interface CommandWidgetConfig extends BaseWidgetConfig {
  commandId: string
}

export type WidgetConfig = BaseWidgetConfig | SensorWidgetConfig | CommandWidgetConfig

export type WidgetType = BaseWidgetConfig['type']
