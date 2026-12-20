import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import type { SensorSnapshot, SensorValue } from '@/types/sensors'

export const useSensorsStore = defineStore('sensors', () => {
  const values = ref<SensorSnapshot>({})
  const lastUpdatedAt = ref<number | null>(null)
  const sensorCount = computed(() => Object.keys(values).length)

  function applySnapshot(snapshot: SensorSnapshot, timestamp: number = Date.now()): void {
    Object.assign(values.value, snapshot)
    lastUpdatedAt.value = timestamp
  }

  function replaceSnapshot(snapshot: SensorSnapshot, timestamp: number = Date.now()): void {
    values.value = { ...snapshot }
    lastUpdatedAt.value = timestamp
  }

  function getValue(sensorId: string): SensorValue | undefined {
    return values.value[sensorId]
  }

  function isActive(sensorId: string, activeWhen: number = 1): boolean {
    return getValue(sensorId) === activeWhen
  }

  function reset(): void {
    values.value = {}
    lastUpdatedAt.value = null
  }

  return {
    values,
    lastUpdatedAt,
    sensorCount,
    applySnapshot,
    replaceSnapshot,
    getValue,
    isActive,
    reset,
  }
})
