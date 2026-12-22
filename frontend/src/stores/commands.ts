import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { CommandCatalog, CommandDefinition } from '@/types/commands'

// TODO, ten store należy napisać do końca na ten moment jest on tylko bazą
export const useCommandsStore = defineStore('commands', () => {
  const catalog = ref<CommandCatalog>({})

  function getValue(commandId: string): CommandDefinition | undefined {
    return catalog.value[commandId]
  }

  return {
    catalog,
    getValue,
  }
})
