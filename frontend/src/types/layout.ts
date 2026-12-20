interface BaseWidget {
  id: string
}

export interface MetricTileWidget extends BaseWidget {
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

export interface IndicatorItem {
  sensorId: string
  label: string
  activeWhen?: number
}

export interface IndicatorGroupWidget extends BaseWidget {
  type: 'indicator-group'
  title?: string
  orientation?: 'horizontal' | 'vertical'
  items: IndicatorItem[]
}

export interface ActuatorAction {
  label: string
  commandId: string
  payload?: string
  variant?: 'primary' | 'secondary' | 'danger'
}

export interface ActuatorRowWidget extends BaseWidget {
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

export interface CommandInputWidget extends BaseWidget {
  type: 'command-input'
  label: string
  commandId: string
  buttonLabel?: string
  defaultPayload?: string
  placeholder?: string
}

export interface ChartTileWidget extends BaseWidget {
  type: 'chart-tile'
  title: string
  sensorIds: string[]
  unit?: string
  windowSeconds?: number
}

export interface MapWidgetConfig extends BaseWidget {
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
