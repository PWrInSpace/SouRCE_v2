import type { IndicatorGroupWidget, WidgetConfig } from '@/types/widgets.ts'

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
