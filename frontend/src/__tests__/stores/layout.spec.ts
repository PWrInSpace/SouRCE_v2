import { beforeEach, describe, expect, it, vi } from 'vitest'
import { createPinia, setActivePinia } from 'pinia'
import { useLayoutStore } from '@/stores/layout'
import type {
  ColumnsNode,
  GridNode,
  StackNode,
  ViewConfig,
  WidgetNode,
  WorkspaceConfig,
} from '@/types/layout'

function createWidgetNode(id: string, type = 'metric'): WidgetNode {
  return {
    id,
    type: 'widget',
    widget: { type, sensorId: 'pressure' },
  }
}

function createSampleWorkspace(overrides: Partial<WorkspaceConfig> = {}): WorkspaceConfig {
  const stackNode: StackNode = {
    id: 'stack-1',
    type: 'stack',
    children: [createWidgetNode('w-1')],
  }

  const gridNode: GridNode = {
    id: 'grid-1',
    type: 'grid',
    columns: 2,
    rows: 1,
    items: [
      {
        placement: { col: 0, row: 0, w: 1, h: 1 },
        node: createWidgetNode('w-2'),
      },
      {
        placement: { col: 1, row: 0, w: 1, h: 1 },
        node: {
          id: 'cmd-1',
          type: 'widget',
          widget: { type: 'button', commandId: 'arm', label: 'ARM' },
        },
      },
    ],
  }

  const columnsNode: ColumnsNode = {
    id: 'cols-1',
    type: 'columns',
    ratio: [1, 2],
    columns: [stackNode, gridNode],
  }

  const views: ViewConfig[] = [
    { id: 'telemetry', title: 'Telemetry', order: 20, root: columnsNode },
    { id: 'overview', title: 'Overview', order: 1, root: stackNode },
    { id: 'control', title: 'Control', order: 10, root: gridNode },
  ]

  return {
    version: '1.0',
    title: 'Launch Console',
    bottomBar: createWidgetNode('status-bar', 'status'),
    views,
    ...overrides,
  }
}

describe('useLayoutStore', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
  })

  it('starts with null workspace, empty views, null bottomBar, null defaultViewId, and no error', () => {
    const store = useLayoutStore()

    expect(store.workspace).toBeNull()
    expect(store.views).toEqual([])
    expect(store.bottomBar).toBeNull()
    expect(store.defaultViewId).toBeNull()
    expect(store.error).toBeNull()
    expect(store.getViewById('main')).toBeUndefined()
  })

  describe('setWorkspace and computed properties', () => {
    it('stores workspace and clears a previously set error', async () => {
      const store = useLayoutStore()
      await store.loadWorkspace(async () => {
        throw new Error('initial load failed')
      })
      expect(store.error).toBe('initial load failed')

      const config = createSampleWorkspace()
      store.setWorkspace(config)

      expect(store.workspace).toEqual(config)
      expect(store.error).toBeNull()
    })

    it('sorts views ascending by order without mutating the source array', () => {
      const store = useLayoutStore()
      const config = createSampleWorkspace()

      store.setWorkspace(config)

      expect(store.views.map((view) => view.id)).toEqual(['overview', 'control', 'telemetry'])
      expect(config.views.map((view) => view.id)).toEqual(['telemetry', 'overview', 'control'])
    })

    it('returns defaultViewId from the lowest-order view rather than the first unsorted element', () => {
      const store = useLayoutStore()
      store.setWorkspace(createSampleWorkspace())

      expect(store.defaultViewId).toBe('overview')
    })

    it('returns empty views and null defaultViewId when workspace has no views', () => {
      const store = useLayoutStore()
      store.setWorkspace(createSampleWorkspace({ views: [] }))

      expect(store.views).toEqual([])
      expect(store.defaultViewId).toBeNull()
    })

    it('exposes bottomBar when configured and returns null when omitted', () => {
      const store = useLayoutStore()
      const withBar = createSampleWorkspace()
      store.setWorkspace(withBar)
      expect(store.bottomBar).toEqual(withBar.bottomBar)

      const withoutBar = createSampleWorkspace({ bottomBar: undefined })
      store.setWorkspace(withoutBar)
      expect(store.bottomBar).toBeNull()
    })
  })

  describe('getViewById', () => {
    it('finds views regardless of order and returns undefined when missing', () => {
      const store = useLayoutStore()
      const config = createSampleWorkspace()
      store.setWorkspace(config)

      expect(store.getViewById('telemetry')).toEqual(config.views[0])
      expect(store.getViewById('overview')).toEqual(config.views[1])
      expect(store.getViewById('missing')).toBeUndefined()
    })
  })

  describe('loadWorkspace', () => {
    it('invokes loader once, stores resolved config, clears error, and returns true', async () => {
      const store = useLayoutStore()
      const config = createSampleWorkspace()
      const loader = vi.fn<() => Promise<WorkspaceConfig>>().mockResolvedValue(config)

      const ok = await store.loadWorkspace(loader)

      expect(ok).toBe(true)
      expect(loader).toHaveBeenCalledTimes(1)
      expect(store.workspace).toEqual(config)
      expect(store.error).toBeNull()
    })

    it('clears a pre-existing error immediately before the loader resolves', async () => {
      const store = useLayoutStore()
      await store.loadWorkspace(async () => {
        throw new Error('previous failure')
      })
      expect(store.error).toBe('previous failure')

      let resolveLoad!: (value: WorkspaceConfig) => void
      const pendingLoader = vi.fn<() => Promise<WorkspaceConfig>>(
        () =>
          new Promise<WorkspaceConfig>((resolve) => {
            resolveLoad = resolve
          }),
      )

      const loadPromise = store.loadWorkspace(pendingLoader)
      expect(store.error).toBeNull()

      const config = createSampleWorkspace()
      resolveLoad(config)
      const ok = await loadPromise

      expect(ok).toBe(true)
      expect(store.workspace).toEqual(config)
      expect(store.error).toBeNull()
    })

    it('captures Error message, returns false, and preserves previous workspace on rejection', async () => {
      const store = useLayoutStore()
      const existing = createSampleWorkspace()
      store.setWorkspace(existing)

      const ok = await store.loadWorkspace(async () => {
        throw new Error('invalid layout JSON')
      })

      expect(ok).toBe(false)
      expect(store.error).toBe('invalid layout JSON')
      expect(store.workspace).toEqual(existing)
    })

    it.each<{ label: string; thrown: unknown }>([
      { label: 'string rejection', thrown: 'network down' },
      { label: 'null rejection', thrown: null },
    ])('uses fallback message for non-Error thrown value: $label', async ({ thrown }) => {
      const store = useLayoutStore()

      const ok = await store.loadWorkspace(async () => {
        throw thrown
      })

      expect(ok).toBe(false)
      expect(store.error).toBe('Failed to load workspace layout.')
    })
  })

  it('resets workspace, computed properties, and error', async () => {
    const store = useLayoutStore()
    store.setWorkspace(createSampleWorkspace())
    await store.loadWorkspace(async () => {
      throw new Error('boom')
    })

    store.reset()

    expect(store.workspace).toBeNull()
    expect(store.views).toEqual([])
    expect(store.bottomBar).toBeNull()
    expect(store.defaultViewId).toBeNull()
    expect(store.error).toBeNull()
  })

  it('isolates state across separate Pinia instances', () => {
    const firstStore = useLayoutStore()
    firstStore.setWorkspace(createSampleWorkspace())

    setActivePinia(createPinia())
    const secondStore = useLayoutStore()

    expect(secondStore.workspace).toBeNull()
    expect(secondStore.views).toEqual([])
    expect(secondStore.error).toBeNull()
  })
})
