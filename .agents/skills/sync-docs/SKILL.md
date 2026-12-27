---
name: sync-docs
description: Synchronizuje docs/architecture.md i (tylko gdy to konieczne) AGENTS.md po wdrożeniu nowej decyzji architektonicznej lub przed mergem PR-a. Użyj, gdy użytkownik prosi o aktualizację dokumentacji po zmianach.
---

# Procedura synchronizacji dokumentacji (SouRCE_v2)

## 1. Zbierz kontekst zmian
- Sprawdź `git status` oraz `git diff` bieżącej gałęzi względem `master` (oraz ustalenia z bieżącej rozmowy).
- Przeczytaj `AGENTS.md` i `docs/architecture.md`.

## 2. Filtr istotności (nie dokumentuj drobiazgów)
- Jeśli zmiany dotyczą wyłącznie lokalnego UI, stylów, drobnego bugfixa albo eksperymentu bez wpływu na architekturę — **nie zmieniaj żadnych plików `.md`** i napisz wprost: „Brak decyzji wymagających aktualizacji dokumentacji”.
- Rozróżniaj **eksperyment** od **zatwierdzonej decyzji**: jeśli w kodzie pojawił się nowy wzorzec lub biblioteka (np. UI kit, wykresy, struktura store'a), najpierw zapytaj użytkownika, czy to już docelowy wybór, czy tylko prototyp.

## 3. Zasady aktualizacji (asymetria)
- **`docs/architecture.md`:**
  - Zaktualizuj sekcje kontraktów (np. schemat `views.json`, zdarzenia SignalR, układ Pinii), zamknij rozstrzygnięte punkty z listy otwartych kwestii i dopisz krótki wpis do tabeli ADR.
  - Zakaz wpisywania nazw tymczasowych branchy, prywatnych pól klas i szczegółów implementacyjnych, które szybko się zestarzeją.
- **`AGENTS.md` (ścisła ochrona przed puchnięciem):**
  - Edytuj **wyłącznie**, jeśli zmieniły się komendy weryfikacyjne (np. nowe skrypty w `frontend/package.json`), doszło nowe twarde ograniczenie wydajności/bezpieczeństwa albo ugruntowana konwencja przekrojowa.
  - Nigdy nie dopisuj reguł stylu, które należą do `.editorconfig`, `.prettierrc.json` lub `eslint.config.ts`.

## 4. Zatwierdzenie
- Najpierw wypisz zwięzłą listę proponowanych zmian (osobno dla `docs/architecture.md` i `AGENTS.md`) oraz pytania o nowe wzorce. Zapisz pliki dopiero po akceptacji.
