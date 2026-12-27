---
name: test-backend-module
description: Tworzy lub aktualizuje testy jednostkowe (xUnit + Moq) dla wskazanego modułu backendowego w backend/<Moduł>/ i weryfikuje je komendami CI (dotnet test). Użyj, gdy użytkownik podaje moduł backendu do przetestowania po napisaniu lub zmianie kodu.
---

# Testowanie modułu backendowego (SouRCE_v2)

## 1. Wejście i rozpoznanie zakresu
- Ustal docelowy moduł `backend/<Moduł>/`. Jeśli użytkownik nie podał nazwy, porównaj katalogi `backend/*/` z `backend.Tests/*/` lub sprawdź `git status`.
- Przeczytaj wszystkie pliki produkcyjne w `backend/<Moduł>/` oraz jeden reprezentatywny plik testowy z `backend.Tests/` (dla zachowania spójnych konwencji).
- Sprawdź, czy `backend.Tests/backend.Tests.csproj` jest zarejestrowany w `SouRCE_v2.slnx` (`dotnet sln SouRCE_v2.slnx list`).

## 2. Konwencje i struktura
- Projekt testowy: `backend.Tests/backend.Tests.csproj` (xUnit + Moq, `<Using Include="Xunit" />` — nie dopisuj `using Xunit;`).
- Lustrzany układ folderów: `backend.Tests/<Moduł>/<Klasa>Tests.cs`, namespace `backend.Tests.<Moduł>`, klasa `public sealed class <Klasa>Tests`.
- Nazwy metod: `MethodName_Condition_ExpectedResult` (bez surowych znaków sterujących lub dużych payloadów w nazwach przypadków).
- Styl według `.editorconfig`: 4 spacje, file-scoped namespace, jawne typy zamiast `var`, dyrektywy `using System...` na górze, klamry Allman.

## 3. Macierz zachowań (co musi być przetestowane)
- **Walidacja fail-fast:** konstruktory, opcje, DTO i parsery (`null`, pusty string/whitespace, wartości graniczne i spoza zakresu, niepoprawny lub niekompletny JSON). Dopasowuj dokładny typ wyjątku (`ArgumentNullException` vs `ArgumentException`).
- **Logika domenowa i edge case'y:** przypadki poprawne (sparametryzowane `[Theory]`/`[InlineData]`), granice przedziałów, duplikaty, konflikty, brakujące klucze oraz niezależność snapshotów po kolejnych mutacjach.
- **Cykl życia zasobów i IO:** mockuj granice IO/interfejsów przez Moq; weryfikuj cleanup przy błędzie inicjalizacji, idempotentne `Dispose()` i `ObjectDisposedException` po zwolnieniu zasobu. Pliki tymczasowe twórz w unikalnym katalogu w `Path.GetTempPath()` i usuwaj w `IDisposable`.
- **Rejestracja DI (`*ServiceCollectionExtensions`):** bindowanie opcji, rejestracja singletonów i fail-fast przy błędnej konfiguracji.
- **Granica test-only:** nie modyfikuj kodu produkcyjnego w `backend/` bez zgody użytkownika. Jeśli fragment wymaga szwu IO lub wykryjesz bug, opisz go w raporcie.

## 4. Weryfikacja i raport
1. Wąski przebieg dla modułu:
   `dotnet test backend.Tests/backend.Tests.csproj --filter "FullyQualifiedName~backend.Tests.<Moduł>"`
2. Pełna weryfikacja zgodna z CI:
   `dotnet build SouRCE_v2.slnx --configuration Release --no-incremental`
   `dotnet test SouRCE_v2.slnx --no-build --configuration Release --verbosity normal`
3. W odpowiedzi podaj: listę utworzonych/zmienionych plików testowych, wynik końcowego przebiegu (passed/failed/skipped) oraz ewentualne luki nietestowalne bez realnego sprzętu lub szwu IO.
