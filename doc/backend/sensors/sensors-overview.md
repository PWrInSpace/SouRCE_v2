# Przegląd Modułu Sensorów

Dokument podsumowuje architekturę i sposób działania systemu zarządzania sensorami w backendzie.

## 1. Model Danych (`ISensor`)
* **`ValueSensor`:** Reprezentuje pojedynczą wartość numeryczną lub stan (np. wysokość, temperatura).
* **`CompositeSensor`:** Reprezentuje struktury złożone, flagi bitowe oraz grupy danych (np. GPS, żyroskop, rejestr błędów) zawierające zagnieżdżone dzieci.

## 2. Konfiguracja i Diagnostyka
* **Fabryka (`SensorFactory`):** Odpowiada za automatyczne budowanie drzewa obiektów na podstawie pliku JSON. Obsługuje bezpośrednie listy, ręcznie zdefiniowane klucze oraz **generowanie zakresowe (właściwość `Range`, np. "0-23")**, co pozwala na zwięzłą konfigurację powtarzalnych struktur bez kopiowania kodu.
* **Logowanie:** Dedykowana metoda debugująca wizualizuje całą strukturę drzewa oraz aktualne wartości w konsoli w formie kolumn.

## 3. Serializacja i Eksport Danych
* **Spłaszczanie Stanu (`ToFlatState`):** Ze względów wydajnościowych (np. na potrzeby komunikacji przez WebSockets), hierarchiczne drzewo sensorów nie jest bezpośrednio serializowane. Jest ono spłaszczane do jednowymiarowego słownika (płaskiej struktury `Klucz -> Wartość`), gdzie pomijane są obiekty `CompositeSensor`, a przesyłane są jedynie końcowe, unikalne wartości liści (`ValueSensor`).