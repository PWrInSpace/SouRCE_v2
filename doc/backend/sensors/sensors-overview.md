# Przegląd Modułu Sensorów

Dokument podsumowuje architekturę i sposób działania systemu zarządzania sensorami w backendzie.

## 1. Model Danych (`ISensor`)
* **`ValueSensor`:** Reprezentuje pojedynczą wartość numeryczną lub stan (np. wysokość, temperatura).
* **`CompositeSensor`:** Reprezentuje struktury złożone, flagi bitowe oraz grupy danych (np. GPS, żyroskop, rejestr błędów) zawierające zagnieżdżone dzieci.

## 3. Konfiguracja i Diagnostyka
* **Fabryka (`SensorFactory`):** Odpowiada za automatyczne budowanie drzewa obiektów na podstawie konfiguracji, obsługując listy, klucze oraz zagnieżdżone obiekty JSON.
* **Logowanie:** Dedykowana metoda debugująca wizualizuje całą strukturę drzewa oraz aktualne wartości w konsoli w formie czytelnych kolumn.
