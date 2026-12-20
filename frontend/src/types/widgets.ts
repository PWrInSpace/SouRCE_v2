export type MetricTileWidget = {
  type: 'metric-tile'
  sensorId: string
  title: string
  unit?: string
  precision?: number
  min?: number
  max?: number
  warnMin?: number
  warnMax?: number
}

export type IndicatorItem = {
  sensorId: string
  label: string
  activeWhen?: number
}

export type IndicatorGroupWidget = {
  type: 'indicator-group'
  title?: string
  orientation?: 'horizontal' | 'vertical'
  items: IndicatorItem[]
}

export type ActuatorAction = {
  label: string
  commandId: string
  payload?: string
  variant?: 'primary' | 'secondary' | 'danger'
}

export type ActuatorRowWidget = {
  type: 'actuator-row'
  label: string
  indicatorSensorId?: string
  actions: ActuatorAction[]
  timedCommand?: {
    commandId: string
    buttonLabel: string
    placeholder?: string
  }
}

export type CommandInputWidget = {
  type: 'command-input'
  label: string
  commandId: string
  buttonLabel?: string
  defaultPayload?: string
  placeholder?: string
}

export type ChartTileWidget = {
  type: 'chart-tile'
  title: string
  sensorIds: string[]
  unit?: string
  windowSeconds?: number
}

export type MapWidgetConfig = {
  type: 'map-widget'
  title?: string
  latSensorId: string
  lonSensorId: string
}

export type WidgetConfig =
  | MetricTileWidget
  | IndicatorGroupWidget
  | ActuatorRowWidget
  | CommandInputWidget
  | ChartTileWidget
  | MapWidgetConfig

export type WidgetType = WidgetConfig['type']
