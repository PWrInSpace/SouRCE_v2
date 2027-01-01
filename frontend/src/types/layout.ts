import type { WidgetConfig } from '@/types/widgets'

export interface WorkspaceConfig {
  version: string
  title: string
  leftBar?: LayoutNode
  rightBar?: LayoutNode
  bottomBar?: LayoutNode
  views: ViewConfig[]
}

export interface ViewConfig {
  id: string
  title: string
  order: number
  root: LayoutNode
}

export type LayoutNode = ColumnsNode | StackNode | GridNode | WidgetNode

interface BaseLayoutNode {
  id: string
  type: string
  title?: string
}

export interface ColumnsNode extends BaseLayoutNode {
  type: 'columns'
  ratio?: number[]
  columns: LayoutNode[]
}

export interface StackNode extends BaseLayoutNode {
  type: 'stack'
  children: LayoutNode[]
}

export interface GridNode extends BaseLayoutNode {
  type: 'grid'
  columns: number
  rows: number
  items: GridItem[]
}

export interface GridItem {
  placement: GridPlacement
  node: LayoutNode
}

export interface GridPlacement {
  col: number
  row: number
  w: number
  h: number
}

export interface WidgetNode extends BaseLayoutNode {
  type: 'widget'
  widget: WidgetConfig
}
