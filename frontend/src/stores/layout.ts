import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import type { LayoutNode, ViewConfig, WorkspaceConfig } from '@/types/layout'

export const useLayoutStore = defineStore('layout', () => {
  const workspace = ref<WorkspaceConfig | null>(null)
  const views = computed<ViewConfig[]>(() =>
    workspace.value
      ? [...workspace.value.views].sort((a: ViewConfig, b: ViewConfig) => a.order - b.order)
      : [],
  )
  const leftBar = computed<LayoutNode | null>(() =>
    workspace.value?.leftBar ?? null)
  const rightBar = computed<LayoutNode | null>(() =>
    workspace.value?.rightBar ?? null)
  const bottomBar = computed<LayoutNode | null>(() =>
    workspace.value?.bottomBar ?? null)
  const defaultViewId = computed<string | null>(() => views.value[0]?.id ?? null)
  const error = ref<string | null>(null)

  function getViewById(viewId: string): ViewConfig | undefined {
    return workspace.value?.views.find((view: ViewConfig) => view.id === viewId)
  }

  function setWorkspace(config: WorkspaceConfig): void {
    workspace.value = config
    error.value = null
  }

  async function loadWorkspace(loader: () => Promise<WorkspaceConfig>): Promise<boolean> {
    error.value = null

    try {
      workspace.value = await loader()
      return true
    } catch (err) {
      error.value = err instanceof Error ? err.message : 'Failed to load workspace layout.'
      return false
    }
  }

  function reset(): void {
    workspace.value = null
    error.value = null
  }

  return {
    workspace,
    views,
    leftBar,
    rightBar,
    bottomBar,
    defaultViewId,
    error,
    getViewById,
    setWorkspace,
    loadWorkspace,
    reset,
  }
})
