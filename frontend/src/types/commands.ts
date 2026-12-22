interface BaseCommandConfig {
  id: string
  description: string
  isFinal: boolean
  payload?: string
}

export interface ProtobufCommandConfig extends BaseCommandConfig {
  kind: 'protobuf'
  device: string
  system: string
  command: string
}

export interface StandardCommandConfig extends BaseCommandConfig {
  kind: 'standard'
  value: string
}

export type CommandDefinition = ProtobufCommandConfig | StandardCommandConfig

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
