import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import type { SensorSnapshot, SensorValue } from '@/types/sensors'

export const useSensorsStore = defineStore('sensors', () => {
  const snapshot = ref<SensorSnapshot>({})
  const lastUpdatedAt = ref<number | null>(null)
  const sensorCount = computed(() => Object.keys(snapshot.value).length)

  function applySnapshot(nextSnapshot: SensorSnapshot, timestamp: number = Date.now()): void {
    Object.assign(snapshot.value, nextSnapshot)
    lastUpdatedAt.value = timestamp
  }

  function replaceSnapshot(nextSnapshot: SensorSnapshot, timestamp: number = Date.now()): void {
    snapshot.value = { ...nextSnapshot }
    lastUpdatedAt.value = timestamp
  }

  function getValue(sensorId: string): SensorValue | undefined {
    return snapshot.value[sensorId]
  }

  function isActive(sensorId: string, activeWhen: number = 1): boolean {
    return getValue(sensorId) === activeWhen
  }

  function reset(): void {
    snapshot.value = {}
    lastUpdatedAt.value = null
  }

  return {
    snapshot,
    lastUpdatedAt,
    sensorCount,
    applySnapshot,
    replaceSnapshot,
    getValue,
    isActive,
    reset,
  }
})
