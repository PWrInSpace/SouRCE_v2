# SouRCE v2

Web-based Ground Control Station (Sounding Rocket Control Environment) for rocket telemetry monitoring and command control.

Documentation: [Architecture & domain overview](docs/architecture.md).

| Service | Stack | Local URL |
| :--- | :--- | :--- |
| Backend | .NET 10, ASP.NET Core | `http://localhost:5150` (`https://localhost:7026`) |
| Frontend | Vue 3, TypeScript, Pinia, Vite | `http://localhost:5173` |

## Prerequisites

| Tool | Version | Notes |
| :--- | :--- | :--- |
| .NET SDK | 10 | Build, run, and test `SouRCE_v2.slnx` |
| Node.js | 24 | Frontend runtime and build tooling |
| Docker | — | Optional, for building the backend image (`backend/Dockerfile`) |

### Configuration

Backend settings are loaded from `backend/appsettings.json` (no `.env` file is required). Override values locally in `backend/appsettings.Development.json`, via environment variables (using `__` as the section separator, e.g. `SerialPort__BaudRate=115200`), or with `dotnet user-secrets`.

| Key | Default | Description |
| :--- | :--- | :--- |
| `Sensors:ConfigPath` | `Configs/SensorConfig.json` | Path to sensor definitions (relative to `backend/` or absolute) |
| `SerialPort:BaudRate` | `115200` | UART baud rate |
| `SerialPort:ChannelCapacity` | `16384` | Bounded incoming byte channel capacity |
| `SerialPort:ReadBufferSize` | `1024` | Serial read buffer size (bytes) |
| `SerialPort:WriteTimeoutMs` | `1000` | Serial write timeout in ms (`-1` for infinite) |

Example `backend/appsettings.Development.json` override:

```json
{
  "Sensors": {
    "ConfigPath": "Configs/SensorConfig.json"
  },
  "SerialPort": {
    "BaudRate": 115200
  }
}
```

## Running Locally

### Backend

```sh
dotnet restore SouRCE_v2.slnx
dotnet run --project backend/backend.csproj
```

Runs on `http://localhost:5150` by default (use `--launch-profile https` for `https://localhost:7026`). In `Development`, OpenAPI metadata is exposed at `/openapi/v1.json`.

### Frontend

```sh
cd frontend && npm ci && npm run dev
```

Serves the app at `http://localhost:5173`. No API proxy is currently configured in `frontend/vite.config.ts`.

### Docker (Backend)

No `docker-compose.yml` is present; the backend image can be built and run directly:

```sh
docker build -f backend/Dockerfile -t source-v2-backend .
docker run --rm -p 8080:8080 source-v2-backend
```

## Codebase Overview

### Backend (`SouRCE_v2.slnx`)

| Path | Purpose |
| :--- | :--- |
| `backend/Sensors/` | Sensor domain model, JSON config loading, factory, and registry |
| `backend/SerialPortMonitor/` | Serial port configuration, factory, monitor, and connection manager |
| `backend/Configs/` | Backend configuration files (`SensorConfig.json`) |
| `backend.Tests/` | xUnit unit tests for backend modules |

### Frontend (`frontend/`)

| Path | Purpose |
| :--- | :--- |
| `frontend/src/components/` | Reusable UI and application shell components |
| `frontend/src/views/` | Route-level views (`DynamicMissionView` and system views) |
| `frontend/src/stores/` | Pinia state stores (`sensors`, `connection`, `commands`, `layout`) |
| `frontend/src/services/` | Data source abstractions and adapters |
| `frontend/src/types/` | TypeScript domain and layout type definitions |
| `frontend/src/router/` | Vue Router configuration |
| `frontend/src/__tests__/` | Vitest unit tests |
| `frontend/e2e/` | Playwright end-to-end tests |

## Common Commands

Run all commands from the repository root:

| Task | Command |
| :--- | :--- |
| Restore & build backend | `dotnet restore SouRCE_v2.slnx && dotnet build SouRCE_v2.slnx --no-restore` |
| Run backend tests | `dotnet test SouRCE_v2.slnx` |
| Install frontend dependencies | `cd frontend && npm ci` |
| Check frontend formatting | `cd frontend && npm run format:check` |
| Format frontend code | `cd frontend && npm run format` |
| Lint frontend (check) | `cd frontend && npm run lint:check` |
| Lint frontend (autofix) | `cd frontend && npm run lint` |
| Type-check frontend | `cd frontend && npm run type-check` |
| Run frontend unit tests | `cd frontend && npx vitest run` |
| Build frontend | `cd frontend && npm run build-only` |
| Install Playwright browsers | `cd frontend && npx playwright install` |
| Run frontend E2E tests | `cd frontend && npm run test:e2e` |

## AI Agents & Skills

| Path | Purpose |
| :--- | :--- |
| [AGENTS.md](AGENTS.md) | Project rules, technical constraints, conventions, and CI commands for AI agents |
| [skills-lock.json](skills-lock.json) | Lockfile with pinned external agent skills |
| `.agents/skills/` | Installed external skills and custom project skills (`audit-agents`, `sync-docs`, `test-backend-module`, `test-frontend-module`) |

To restore external skills from `skills-lock.json` after cloning:

```sh
npx skills install
```
