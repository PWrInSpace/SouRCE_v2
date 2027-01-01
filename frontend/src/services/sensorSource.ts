import type { ConnectionStatus } from '@/types/connections'
import type { WorkspaceConfig } from '@/types/layout'
import type { SensorSnapshot } from '@/types/sensors'

export interface SensorSourceHandlers {
  onSnapshot: (snapshot: SensorSnapshot) => void
  onStatusChange: (status: ConnectionStatus, error?: string | null) => void
  onLayoutUpdated?: (workspace: WorkspaceConfig) => void
}

export interface SensorSource {
  readonly name: string
  loadWorkspace(): Promise<WorkspaceConfig>
  connect(handlers: SensorSourceHandlers): Promise<void>
  disconnect(): Promise<void>
}
