import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { CommandCatalog, CommandDefinition } from '@/types/commands'

export const useCommandsStore = defineStore('commands', () => {
  const values = ref<CommandCatalog>({})

  function getValue(commandId: string): CommandDefinition | undefined {
    return values.value[commandId]
  }

  return { getValue }
})
