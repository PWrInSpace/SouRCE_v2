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

interface BaseLayoutNode {
  id: string
}

export interface SplitColumnsNode extends BaseLayoutNode {
  type: 'split-columns'
  ratio?: number[]
  columns: LayoutNode[]
}

export interface VerticalStackNode extends BaseLayoutNode {
  type: 'vertical-stack'
  title?: string
  children: LayoutNode[]
}

export interface GridPlacement {
  col: number
  row: number
  w: number
  h: number
}

export interface GridItem {
  placement: GridPlacement
  node: LayoutNode
}

export interface GridNode extends BaseLayoutNode {
  type: 'grid'
  columns: number
  items: GridItem[]
}

export interface WidgetNode extends BaseLayoutNode {
  type: 'widget'
  widget: WidgetConfig
}

export type LayoutNode = SplitColumnsNode | VerticalStackNode | GridNode | WidgetNode

export interface ViewConfig {
  id: string
  title: string
  order: number
  root: LayoutNode
}

export interface WorkspaceConfig {
  version: string
  title: string
  global?: {
    bottomBar?: IndicatorGroupWidget
  }
  views: ViewConfig[]
}
