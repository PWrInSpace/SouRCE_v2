interface BaseCommandDefinition {
  id: string
  description: string
  isFinal: boolean
  payload?: string
}

export interface ProtobufCommandDefinition extends BaseCommandDefinition {
  kind: 'protobuf'
  device: string
  system: string
  command: string
}

export interface StandardCommandDefinition extends BaseCommandDefinition {
  kind: 'standard'
  value: string
}

export type CommandDefinition = ProtobufCommandDefinition | StandardCommandDefinition

export type CommandCatalog = Record<string, CommandDefinition>

export interface CommandExecutionRequest {
  commandId: string
  payload?: string
}

export interface PendingCommandConfirmation {
  command: CommandDefinition
  payload?: string
}

export type CommandExecutionResult = { ok: true } | { ok: false; error: string }
