---
name: audit-agents
description: Przeprowadza krytyczny audyt (pruning) AGENTS.md i docs/architecture.md pod kątem długu, dogmatów i rozjazdów z kodem. Użyj po większym kamieniu milowym lub gdy użytkownik prosi o audyt dokumentacji agenta.
---

# Krytyczny audyt konfiguracji agenta (Staff Engineer Pruning)

## 1. Tryb działania
- Na czas tego zadania **nie traktuj `AGENTS.md` ani `docs/architecture.md` jako świętości** — szukaj w nich nieaktualnych założeń, sprzeczności między oboma plikami oraz zamrożonych nawyków z wczesnego etapu projektu.
- Nadrzędnym źródłem faktów jest aktualny kod (`backend.csproj`, `frontend/package.json`, `.github/workflows/ci.yml`, `.editorconfig`, `.prettierrc.json`, `eslint.config.ts`), ale jeśli kod zawiera antywzorzec — wskaż go zamiast wpisywać jako regułę.

## 2. Ocena `AGENTS.md` (3 kategorie)
Każdą regułę w `AGENTS.md` zaklasyfikuj jako:
- **[TWARDE]** realne ryzyko błędu, wydajności, bezpieczeństwa lub niezgodności ze sprzętem,
- **[IDIOMATYCZNE]** dobra praktyka z 1-zdaniowym uzasadnieniem,
- **[DO WYCIĘCIA]** dogmat, duplikat lintera/formatera lub nieaktualna reguła.

Budżet docelowy dla `AGENTS.md`: **maksymalnie ~50–60 linii**.

## 3. Spójność z `docs/architecture.md`
- Wyłap sprzeczności między `AGENTS.md` a `docs/architecture.md`.
- Sprawdź, czy żadna „otwarta kwestia” nie została już w praktyce rozstrzygnięta w kodzie i czy do `architecture.md` nie przeniknęły detale implementacyjne.

## 4. Wynik
- Wypisz zwięzły raport (co wyciąć, co poprawić, jakie antywzorce widać w nowym kodzie) i pokaż propozycję zmian przed edycją plików.
