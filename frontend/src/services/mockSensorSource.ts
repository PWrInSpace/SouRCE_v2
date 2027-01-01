import type { WorkspaceConfig } from '@/types/layout'
import type { SensorSnapshot } from '@/types/sensors'
import type { SensorSource, SensorSourceHandlers } from '@/services/sensorSource'
import { INITIAL_MOCK_SNAPSHOT, MOCK_WORKSPACE } from '@/services/mockFixtures'

export interface MockSensorSourceOptions {
  intervalMs?: number
}

function round2(value: number): number {
  return Math.round(value * 100) / 100
}

export class MockSensorSource implements SensorSource {
  readonly name = 'mock'

  private readonly intervalMs: number
  private timerId: ReturnType<typeof globalThis.setInterval> | null = null
  private handlers: SensorSourceHandlers | null = null
  private state: SensorSnapshot = { ...INITIAL_MOCK_SNAPSHOT }
  private tick = 0

  constructor(options: MockSensorSourceOptions = {}) {
    this.intervalMs = options.intervalMs ?? 200
  }

  loadWorkspace(): Promise<WorkspaceConfig> {
    return Promise.resolve(structuredClone(MOCK_WORKSPACE))
  }

  async connect(handlers: SensorSourceHandlers): Promise<void> {
    this.clearTimer()
    this.tick = 0
    this.state = { ...INITIAL_MOCK_SNAPSHOT }
    this.handlers = handlers

    handlers.onStatusChange('connecting')
    handlers.onStatusChange('connected')
    handlers.onSnapshot({ ...this.state })

    this.timerId = globalThis.setInterval(() => {
      this.emitNextTick()
    }, this.intervalMs)
  }

  async disconnect(): Promise<void> {
    this.clearTimer()
    const currentHandlers = this.handlers
    this.handlers = null
    currentHandlers?.onStatusChange('disconnected')
  }

  private emitNextTick(): void {
    if (!this.handlers) {
      return
    }

    this.tick += 1
    const t = this.tick

    const update: SensorSnapshot = {
      ALTITUDE: round2(Math.max(0, 1500 + 1500 * Math.sin(t / 15))),
      N2_VENT_CHARGER_TEMP: round2(21.5 + 3.5 * Math.sin(t / 20)),
      N2_VENT_CONSUMPTION: round2(0.42 + 0.18 * Math.sin(t / 10)),
      TANK_WEIGHT: round2(12.4 + 2.6 * Math.sin(t / 25)),
      SEP_1: Math.floor(t / 10) % 2,
    }

    Object.assign(this.state, update)
    this.handlers.onSnapshot(update)
  }

  private clearTimer(): void {
    if (this.timerId !== null) {
      globalThis.clearInterval(this.timerId)
      this.timerId = null
    }
  }
}
