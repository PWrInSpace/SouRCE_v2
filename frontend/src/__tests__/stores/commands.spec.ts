import { beforeEach, describe, expect, it } from 'vitest'
import { createPinia, setActivePinia } from 'pinia'
import { useCommandsStore } from '@/stores/commands'
import type { ProtobufCommandConfig, StandardCommandConfig } from '@/types/commands'

describe('useCommandsStore', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
  })

  it('starts with an empty catalog and returns undefined for missing commands', () => {
    const store = useCommandsStore()

    expect(store.catalog).toEqual({})
    expect(store.getValue('ignite')).toBeUndefined()
  })

  it('returns both protobuf and standard command definitions and undefined for unknown IDs', () => {
    const store = useCommandsStore()
    const protobufCommand: ProtobufCommandConfig = {
      id: 'ignite',
      description: 'Ignite main engine',
      isFinal: true,
      payload: '0x01',
      kind: 'protobuf',
      device: 'obc',
      system: 'propulsion',
      command: 'IGNITE',
    }
    const standardCommand: StandardCommandConfig = {
      id: 'ping',
      description: 'Ping receiver',
      isFinal: false,
      kind: 'standard',
      value: 'PING',
    }

    store.catalog = {
      ignite: protobufCommand,
      ping: standardCommand,
    }

    expect(store.getValue('ignite')).toEqual(protobufCommand)
    expect(store.getValue('ping')).toEqual(standardCommand)
    expect(store.getValue('unknown')).toBeUndefined()
  })

  it('reflects overwrites and catalog clearing', () => {
    const store = useCommandsStore()
    const initial: StandardCommandConfig = {
      id: 'abort',
      description: 'Initial abort',
      isFinal: true,
      kind: 'standard',
      value: 'ABORT_1',
    }
    const updated: StandardCommandConfig = {
      id: 'abort',
      description: 'Updated abort',
      isFinal: true,
      kind: 'standard',
      value: 'ABORT_2',
    }

    store.catalog = { abort: initial }
    expect(store.getValue('abort')).toEqual(initial)

    store.catalog.abort = updated
    expect(store.getValue('abort')).toEqual(updated)

    store.catalog = {}
    expect(store.getValue('abort')).toBeUndefined()
  })

  it('isolates catalog state across separate Pinia instances', () => {
    const firstStore = useCommandsStore()
    firstStore.catalog = {
      ping: {
        id: 'ping',
        description: 'Ping receiver',
        isFinal: false,
        kind: 'standard',
        value: 'PING',
      },
    }

    setActivePinia(createPinia())
    const secondStore = useCommandsStore()

    expect(secondStore.catalog).toEqual({})
    expect(secondStore.getValue('ping')).toBeUndefined()
  })
})
