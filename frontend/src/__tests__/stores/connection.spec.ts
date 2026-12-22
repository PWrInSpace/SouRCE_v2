import { beforeEach, describe, expect, it } from 'vitest'
import { createPinia, setActivePinia } from 'pinia'
import { useConnectionStore } from '@/stores/connection'
import type { ConnectionStatus } from '@/types/connections'

describe('useConnectionStore', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
  })

  it('starts disconnected with no error or source name', () => {
    const store = useConnectionStore()

    expect(store.status).toBe('disconnected')
    expect(store.lastError).toBeNull()
    expect(store.activeSourceName).toBeNull()
    expect(store.isConnected).toBe(false)
  })

  it.each<{ label: string; status: ConnectionStatus; expected: boolean }>([
    { label: 'disconnected', status: 'disconnected', expected: false },
    { label: 'connecting', status: 'connecting', expected: false },
    { label: 'connected', status: 'connected', expected: true },
    { label: 'reconnecting', status: 'reconnecting', expected: false },
    { label: 'error', status: 'error', expected: false },
  ])('computes isConnected correctly for status: $label', ({ status, expected }) => {
    const store = useConnectionStore()

    store.setStatus(status)

    expect(store.status).toBe(status)
    expect(store.isConnected).toBe(expected)
  })

  describe('setStatus and lastError semantics', () => {
    it('sets lastError when errorMessage is provided', () => {
      const store = useConnectionStore()

      store.setStatus('error', 'UART timeout')

      expect(store.status).toBe('error')
      expect(store.lastError).toBe('UART timeout')
    })

    it.each<{ label: string; nextStatus: ConnectionStatus }>([
      { label: 'reconnecting', nextStatus: 'reconnecting' },
      { label: 'disconnected', nextStatus: 'disconnected' },
      { label: 'connecting', nextStatus: 'connecting' },
      { label: 'error', nextStatus: 'error' },
    ])(
      'preserves previous lastError when transitioning to $label without errorMessage',
      ({ nextStatus }) => {
        const store = useConnectionStore()
        store.setStatus('error', 'UART timeout')

        store.setStatus(nextStatus)

        expect(store.status).toBe(nextStatus)
        expect(store.lastError).toBe('UART timeout')
      },
    )

    it('clears lastError automatically when transitioning to connected without errorMessage', () => {
      const store = useConnectionStore()
      store.setStatus('error', 'UART timeout')

      store.setStatus('connected')

      expect(store.status).toBe('connected')
      expect(store.isConnected).toBe(true)
      expect(store.lastError).toBeNull()
    })

    it('keeps explicit errorMessage even when transitioning to connected', () => {
      const store = useConnectionStore()

      store.setStatus('connected', 'degraded link')

      expect(store.status).toBe('connected')
      expect(store.isConnected).toBe(true)
      expect(store.lastError).toBe('degraded link')
    })

    it('clears lastError when explicit null is passed for any status', () => {
      const store = useConnectionStore()
      store.setStatus('error', 'UART timeout')

      store.setStatus('disconnected', null)

      expect(store.status).toBe('disconnected')
      expect(store.lastError).toBeNull()
    })

    it('treats empty string errorMessage as an explicit value instead of undefined', () => {
      const store = useConnectionStore()
      store.setStatus('error', 'UART timeout')

      store.setStatus('connected', '')

      expect(store.lastError).toBe('')
    })
  })

  describe('setSourceName', () => {
    it('sets and clears activeSourceName without altering status or lastError', () => {
      const store = useConnectionStore()
      store.setStatus('error', 'checksum mismatch')

      store.setSourceName('/dev/ttyUSB0')
      expect(store.activeSourceName).toBe('/dev/ttyUSB0')
      expect(store.status).toBe('error')
      expect(store.lastError).toBe('checksum mismatch')

      store.setSourceName(null)
      expect(store.activeSourceName).toBeNull()
      expect(store.status).toBe('error')
      expect(store.lastError).toBe('checksum mismatch')
    })
  })

  it('resets status, lastError, activeSourceName, and isConnected', () => {
    const store = useConnectionStore()
    store.setStatus('connected', 'warning')
    store.setSourceName('/dev/ttyACM0')

    store.reset()

    expect(store.status).toBe('disconnected')
    expect(store.lastError).toBeNull()
    expect(store.activeSourceName).toBeNull()
    expect(store.isConnected).toBe(false)
  })

  it('isolates state across separate Pinia instances', () => {
    const firstStore = useConnectionStore()
    firstStore.setStatus('connected')
    firstStore.setSourceName('mock')

    setActivePinia(createPinia())
    const secondStore = useConnectionStore()

    expect(secondStore.status).toBe('disconnected')
    expect(secondStore.lastError).toBeNull()
    expect(secondStore.activeSourceName).toBeNull()
    expect(secondStore.isConnected).toBe(false)
  })
})
