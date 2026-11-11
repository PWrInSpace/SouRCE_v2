# Commands Module Overview

This document summarizes the architecture, design decisions, and operation of the backend command management system in the ground station application.

## 1. Data Model (`ICommand` and `ICommand<T>`)
* **`ICommand`:** The core base interface implemented by all commands, allowing them to be stored in collections (`IReadOnlyList<ICommand>`):
  * **`Trigger` (`string`):** Unique command identifier (e.g. `"oxiFillOpen"`).
  * **`Description` (`string`):** Text label used by the UI (e.g. `"OPEN"`).
  * **`CommandType` (`string?`):** Action type (e.g. `"OPEN"`, `"CLOSE"`, `"INPUT_COMMAND"`) used by the frontend to style buttons.
  * **`IsFinal` (`bool`):** Flag for critical actions that require confirmation before execution.
  * **`Value` (`object`):** Non-generic reference to the command's value/payload for logging and general processing.

* **`ICommand<out T>` / `Command<T>`:** Generic interfaces and implementation providing strongly typed access to `Value`:
  * **`LoraCommandValue` (for onboard/Protobuf commands):**
    * `Device`: Target onboard device identifier (e.g. `"TANWA"`, `"OBC"`, `"ALL"`).
    * `System`: Target subsystem name (e.g. `"OX_MAIN_VALVE"`, `"MCB"`).
    * `Command`: Hexadecimal string representation (e.g. `"0x42"`).
    * `Payload`: Optional data string or parameter argument.
    * `ToString()`: Formats the command target as `"{Device}/{System}/{Command}"`.
  * **`string` (for text/StandardCommand):** Raw command string sent to ground stations (e.g. `"GS;NOW"`).

## 2. Management and Configuration
* **Factory (`CommandFactory`):** Validates DTO data and builds `Command` instances.
* **Manager (`CommandManager`):** Stores registered commands in memory and allows lookup by trigger.
* **Config (`CommandConfig.json`):** JSON file with the command definitions.
* **Logging:** Startup debug method that prints all loaded commands to the console in a table.


## 3. API Endpoints
* **`GET /api/commands`:** Returns the list of all registered commands for the frontend.
