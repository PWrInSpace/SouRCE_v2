---
name: test-frontend-module
description: Tworzy lub aktualizuje testy jednostkowe (Vitest + Vue Test Utils + Pinia) dla wskazanego store'a, komponentu lub modułu w frontend/src/ i weryfikuje je komendami CI. Użyj, gdy użytkownik podaje moduł frontendu do przetestowania po napisaniu lub zmianie kodu.
---

# Testowanie modułu frontendowego (SouRCE_v2)

## 1. Wejście i rozpoznanie zakresu
- Ustal docelowy plik lub katalog w `frontend/src/` (np. `stores/sensors`, `components/MetricTile`, `composables/...`). Jeśli użytkownik nie wskazał konkretu, porównaj `frontend/src/` z `frontend/src/__tests__/` lub sprawdź `git status`.
- Przeczytaj kod źródłowy celu, powiązane typy z `frontend/src/types/` oraz istniejący test z `frontend/src/__tests__/` (np. `App.spec.ts`).

## 2. Konwencje i struktura (`SouRCE_v2`)
- Stack: **Vitest** (`jsdom`, jawne importy `describe`, `it`, `expect`, `beforeEach`, `vi` z `'vitest'`), **`@vue/test-utils`** (`mount`) dla komponentów, **`pinia`** (`setActivePinia(createPinia())` w `beforeEach`) dla store'ów.
- Umiejscowienie: lustrzanie w `frontend/src/__tests__/<obszar>/<Nazwa>.spec.ts` (np. `frontend/src/__tests__/stores/sensors.spec.ts`, `frontend/src/__tests__/components/MetricTile.spec.ts`).
- Nie mieszaj testów E2E (`frontend/e2e/`, Playwright) z testami jednostkowymi.
- Styl weryfikuj narzędziami projektu (`frontend/.prettierrc.json`, `frontend/eslint.config.ts`) — nie duplikuj reguł formatera.

## 3. Macierz zachowań (co testować)
- **Store'y Pinia (`frontend/src/stores/`):** stan początkowy, akcje (happy path, nadpisywanie, brakujące/puste dane, reset), gettery/computed, spójność płaskich słowników `Record<string, ...>` i izolacja instancji między testami.
- **Komponenty Vue (`*.vue`):** zachowanie „black-box” przez `props`, `emits`, sloty i renderowany DOM (bez testowania prywatnych detali implementacji), warianty dynamicznego renderowania (`<component :is="...">` / `v-if`), stany brzegowe (brak danych, flaga potwierdzenia `IsFinal`), mockowanie zależności zewnętrznych / SignalR przez `vi.fn()` / `vi.mock()`.
- **Wydajność i czystość testów:** dla wykresów/buforów live nie wymagaj głębokiej reaktywności; brak zewnętrznych wywołań sieciowych (offline-first); sprzątaj timery/mocki (`vi.restoreAllMocks()`, `vi.useRealTimers()`).
- **Granica test-only:** nie modyfikuj kodu produkcyjnego w `frontend/src/` bez zgody użytkownika; wykryte bugi lub brakujące szwy zgłoś w raporcie.

## 4. Weryfikacja i raport (z katalogu `frontend/`)
1. Wąski przebieg dla nowego pliku:
   `npx vitest run src/__tests__/<ścieżka>.spec.ts`
2. Pełna weryfikacja zgodna z CI (zawsze `npx vitest run`, nigdy samo `npm run test:unit`, które wchodzi w tryb watch):
   - `npx vitest run`
   - `npm run type-check`
   - `npm run lint:check`
   - `npm run format:check`
3. W odpowiedzi podaj: listę utworzonych/zmienionych plików `*.spec.ts`, wynik przebiegu Vitest (passed/failed/skipped) oraz ewentualne ograniczenia `jsdom` (np. API przeglądarkowe wymagające Playwrighta).
