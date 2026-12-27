# AGENTS.md — SouRCE_v2

Webowa stacja naziemna (Ground Control Station) dla rakiety sondażowej: backend **.NET 10 (C#)** + frontend **Vue 3 / TypeScript / Pinia**.
Szerszy kontekst domenowy i docelowa architektura: `docs/architecture.md` (czytaj tylko przy zadaniach architektonicznych lub międzymodułowych).

## 1. Zasady pracy i myślenia krytycznego
- **Kwestionuj zastany kod (Anti-Cargo-Cult):** jeśli przy nowym zadaniu istniejący wzorzec w kodzie wygląda na nieoptymalny, przekombinowany lub niebezpieczny wątkowo, masz prawo go zakwestionować i zaproponować prostsze/lepsze rozwiązanie zamiast ślepo go kopiować.
- **Nie zgaduj przy rozbieżnościach:** w razie sprzeczności między kodem, dokumentacją a wymaganiami (lub przed większą zmianą architektoniczną / dodaniem nowej biblioteki) — zapytaj użytkownika.
- **`SouRCE` (v1) jest wyłącznie READ-ONLY:** nigdy nie edytuj ani nie twórz plików w podpiętym równolegle repozytorium v1 (służy tylko jako referencja domenowa).

## 2. Twarde ograniczenia (sprzęt, bezpieczeństwo, wydajność)
- **Tor sprzętowy i Protobuf (bez gRPC):** `OBC <- LoRa -> odbiornik <- UART -> Backend`. Przez radio i UART przechodzą surowe ramki z czystym Protobufem (`proto/frames.proto`), nie gRPC. Nie edytuj ręcznie wygenerowanego `backend/Protobuf/Frames.cs` — zawsze regeneruj go przez `protoc`.
- **Offline-first na poligonie:** aplikacja musi działać bez dostępu do internetu. Zero zewnętrznych CDN, zdalnych fontów, skryptów czy kafelków map bez lokalnego fallbacku w runtime.
- **Ograniczone bufory I/O i cykl życia zasobów:** strumienie z UART i telemetrii muszą używać ograniczonych buforów z jawną polityką przepełnienia (`Channel.CreateBounded` — nigdy `CreateUnbounded`, by uniknąć OOM i wyświetlania opóźnionej telemetrii). Jawnie zwalniaj uchwyty OS (`SerialPort`, pętle tła, `IDisposable`/`IAsyncDisposable`) i dbaj o atomowość odczytu stanu telemetrii między wątkiem parsera a wysyłką.
- **Fail-fast konfiguracji na starcie:** błędy w plikach `backend/Configs/*.json` muszą przerywać start backendu z czytelnym błędem — niedopuszczalne jest wykrycie złej konfiguracji dopiero w trakcie operacji startowych.
- **Wykresy live na froncie:** bufory historii punktów i instancje wykresów trzymaj poza głęboką reaktywnością Vue (`shallowRef` / `markRaw`) z wyłączonymi animacjami przejść, by nie zablokować wątku UI przy ciągłym napływie telemetrii.

## 3. Domyślne konwencje (odejdź, jeśli prostsze rozwiązanie ma więcej sensu)
- **Styl i formatowanie:** źródłem prawdy są `.editorconfig`, `frontend/.prettierrc.json` oraz `frontend/eslint.config.ts` — nie zgaduj reguł stylu, weryfikuj je narzędziami poniżej.
- **Separacja domeny od układu UI:** konfiguracje protokołowe (`SensorConfig.json`, `CommandConfig.json`) opisują dane i komendy, a nie układ zakładek/paneli konkretnego stanowiska (bez zaszłości z JavaFX typu `destinationControllerNames`).
- **Backend (.NET 10):** moduły feature-sliced (`backend/<Moduł>/`), bez tworzenia pustych podwarstw na siłę w małych modułach. Dla wariantowych DTO z JSON-a preferuj `record` + `required` (`System.Text.Json`). Interfejsy twórz na granicach IO/modułów, nie jako puste odpowiedniki 1:1. Loguj strukturalnie i pamiętaj o throttlingu logów na gorących ścieżkach błędów z UART.
- **Frontend (Vue 3 / Pinia):** `<script setup lang="ts">` z typowanymi `defineProps`/`defineEmits`. W Pinii trzymaj stan telemetrii jako płaskie, serializowalne obiekty (`Record<string, ...>`). Konfigurowalne dashboardy renderuj przez mapę komponentów (`<component :is="...">`), chyba że dla 2–3 lokalnych wariantów jawny `v-if` daje prostszy kod i lepsze typowanie.

## 4. Komendy weryfikacyjne (zgodne z CI)
- **Backend (z root repozytorium):**
  - `dotnet restore && dotnet build SouRCE_v2.slnx --no-restore`
  - `dotnet test --no-build` *(gdy projekt testów jest obecny w solucji)*
  - Regeneracja Protobuf: `protoc -I=proto backend/Protobuf/Generated proto/frames.proto`
- **Frontend (w katalogu `frontend/`):**
  - `npm run format:check` (`npm run format` do zapisu)
  - `npm run lint:check` (`npm run lint` z autofixem Oxlint + ESLint)
  - `npm run type-check`
  - `npx vitest run` *(samo `npm run test:unit` uruchamia tryb watch)*
  - `npm run build-only` / `npm run test:e2e`
