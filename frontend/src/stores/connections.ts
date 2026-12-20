import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import type { ConnectionStatus } from '@/types/connections'

export const useConnectionsStore = defineStore('connections', () => {
  const status = ref<ConnectionStatus>('disconnected')
  const lastError = ref<string | null>(null)
  const activeSourceName = ref<string | null>(null)
  const isConnected = computed(() => status.value === 'connected')

  function setStatus(nextStatus: ConnectionStatus, errorMessage?: string | null): void {
    status.value = nextStatus
    if (errorMessage !== undefined) {
      lastError.value = errorMessage
    } else if (nextStatus === 'connected') {
      lastError.value = null
    }
  }

  function setSourceName(name: string | null): void {
    activeSourceName.value = name
  }

  function reset(): void {
    status.value = 'disconnected'
    lastError.value = null
    activeSourceName.value = null
  }

  return {
    status,
    lastError,
    activeSourceName,
    isConnected,
    setStatus,
    setSourceName,
    reset
  }
})
