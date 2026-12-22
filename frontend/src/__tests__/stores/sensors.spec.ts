import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { createPinia, setActivePinia } from 'pinia'
import { useSensorsStore } from '@/stores/sensors'
import type { SensorSnapshot } from '@/types/sensors'

describe('useSensorsStore', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
  })

  afterEach(() => {
    vi.useRealTimers()
  })

  it('starts with an empty snapshot and null timestamp', () => {
    const store = useSensorsStore()

    expect(store.snapshot).toEqual({})
    expect(store.lastUpdatedAt).toBeNull()
    expect(store.sensorCount).toBe(0)
    expect(store.getValue('pressure')).toBeUndefined()
    expect(store.isActive('valve')).toBe(false)
  })

  describe('applySnapshot', () => {
    it('adds keys, updates sensorCount, and records explicit timestamp', () => {
      const store = useSensorsStore()

      store.applySnapshot({ pressure: 101.3, valve: 1 }, 1_000)

      expect(store.snapshot).toEqual({ pressure: 101.3, valve: 1 })
      expect(store.sensorCount).toBe(2)
      expect(store.lastUpdatedAt).toBe(1_000)
    })

    it('merges new keys, preserves untouched keys, and overwrites existing values including falsy and negative numbers', () => {
      const store = useSensorsStore()
      store.applySnapshot({ pressure: 101.3, temperature: 22.5, valve: 1 }, 1_000)

      store.applySnapshot({ temperature: -12.5, valve: 0, altitude: 320 }, 2_000)

      expect(store.snapshot).toEqual({
        pressure: 101.3,
        temperature: -12.5,
        valve: 0,
        altitude: 320,
      })
      expect(store.sensorCount).toBe(4)
      expect(store.lastUpdatedAt).toBe(2_000)
    })

    it('preserves existing entries while updating timestamp when applying an empty snapshot', () => {
      const store = useSensorsStore()
      store.applySnapshot({ pressure: 42 }, 1_000)

      store.applySnapshot({}, 2_500)

      expect(store.snapshot).toEqual({ pressure: 42 })
      expect(store.sensorCount).toBe(1)
      expect(store.lastUpdatedAt).toBe(2_500)
    })

    it('defaults timestamp to Date.now()', () => {
      vi.useFakeTimers()
      vi.setSystemTime(1_700_000_000_000)

      const store = useSensorsStore()
      store.applySnapshot({ pressure: 100 })

      expect(store.lastUpdatedAt).toBe(1_700_000_000_000)
    })
  })

  describe('replaceSnapshot', () => {
    it('replaces the entire snapshot and drops removed keys', () => {
      const store = useSensorsStore()
      store.applySnapshot({ pressure: 101.3, oldSensor: 5 }, 1_000)

      store.replaceSnapshot({ altitude: 500 }, 2_000)

      expect(store.snapshot).toEqual({ altitude: 500 })
      expect(store.sensorCount).toBe(1)
      expect(store.getValue('pressure')).toBeUndefined()
      expect(store.getValue('oldSensor')).toBeUndefined()
      expect(store.getValue('altitude')).toBe(500)
      expect(store.lastUpdatedAt).toBe(2_000)
    })

    it('defaults timestamp to Date.now()', () => {
      vi.useFakeTimers()
      vi.setSystemTime(1_700_000_001_234)

      const store = useSensorsStore()
      store.replaceSnapshot({ altitude: 250 })

      expect(store.lastUpdatedAt).toBe(1_700_000_001_234)
    })

    it('stores a defensive shallow copy so external mutation does not affect the store', () => {
      const store = useSensorsStore()
      const input: SensorSnapshot = { pressure: 10 }

      store.replaceSnapshot(input, 1_000)
      input.pressure = 999
      input.extra = 1

      expect(store.snapshot).toEqual({ pressure: 10 })
      expect(store.sensorCount).toBe(1)
    })

    it('clears entries while updating timestamp when replacing with an empty snapshot', () => {
      const store = useSensorsStore()
      store.applySnapshot({ pressure: 10 }, 1_000)

      store.replaceSnapshot({}, 3_000)

      expect(store.snapshot).toEqual({})
      expect(store.sensorCount).toBe(0)
      expect(store.lastUpdatedAt).toBe(3_000)
    })
  })

  describe('getValue', () => {
    it('returns exact values for zero, positive integers, and negative floats, and undefined for missing IDs', () => {
      const store = useSensorsStore()
      store.replaceSnapshot({ zero: 0, positive: 42, negativeFloat: -3.75 }, 1_000)

      expect(store.getValue('zero')).toBe(0)
      expect(store.getValue('positive')).toBe(42)
      expect(store.getValue('negativeFloat')).toBe(-3.75)
      expect(store.getValue('unknown')).toBeUndefined()
    })
  })

  describe('isActive', () => {
    it('matches 1 by default and returns false for other values and missing sensors', () => {
      const store = useSensorsStore()
      store.replaceSnapshot({ on: 1, off: 0, two: 2, neg: -1 }, 1_000)

      expect(store.isActive('on')).toBe(true)
      expect(store.isActive('off')).toBe(false)
      expect(store.isActive('two')).toBe(false)
      expect(store.isActive('neg')).toBe(false)
      expect(store.isActive('missing')).toBe(false)
    })

    it('supports active-low threshold 0 without matching missing sensors', () => {
      const store = useSensorsStore()
      store.replaceSnapshot({ closed: 0, open: 1 }, 1_000)

      expect(store.isActive('closed', 0)).toBe(true)
      expect(store.isActive('open', 0)).toBe(false)
      expect(store.isActive('missing', 0)).toBe(false)
    })

    it('supports custom non-binary activeWhen values', () => {
      const store = useSensorsStore()
      store.replaceSnapshot({ state: 3 }, 1_000)

      expect(store.isActive('state', 3)).toBe(true)
      expect(store.isActive('state', 1)).toBe(false)
    })
  })

  it('resets snapshot, sensorCount, and lastUpdatedAt', () => {
    const store = useSensorsStore()
    store.applySnapshot({ pressure: 101.3, valve: 1 }, 1_000)

    store.reset()

    expect(store.snapshot).toEqual({})
    expect(store.sensorCount).toBe(0)
    expect(store.lastUpdatedAt).toBeNull()
    expect(store.getValue('pressure')).toBeUndefined()
  })

  it('isolates state across separate Pinia instances', () => {
    const firstStore = useSensorsStore()
    firstStore.applySnapshot({ pressure: 101.3 }, 5_000)

    setActivePinia(createPinia())
    const secondStore = useSensorsStore()

    expect(secondStore.snapshot).toEqual({})
    expect(secondStore.sensorCount).toBe(0)
    expect(secondStore.lastUpdatedAt).toBeNull()
  })
})
