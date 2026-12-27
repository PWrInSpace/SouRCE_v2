# SouRCE_v2 — Architektura i Założenia Domenowe

Dokument opisuje kontekst biznesowy i docelową architekturę projektu **SouRCE_v2** (*Sounding Rocket Control
Environment*). W razie rozbieżności między dokumentacją, wymaganiami a zastanym kodem należy je rozstrzygać jawnie z
użytkownikiem zgodnie z zasadami w `AGENTS.md`.

---

## 1. Cel systemu i migracja z `SouRCE` v1

**SouRCE_v2** to webowa stacja naziemna (*Ground Control Station / Mission Control*) do dwukierunkowej komunikacji z
rakietą sondażową (odbiór telemetrii oraz wysyłanie komend sterujących). Zastępuje desktopową aplikację `SouRCE` v1
(Java 11 / JavaFX), której repozytorium służy wyłącznie jako referencja domenowa (**READ-ONLY**).

### Co przenosimy z `SouRCE` v1

* Domenową koncepcję obsługi portu szeregowego oraz odbioru i parsowania binarnych ramek radiowych.
* Uproszczony katalog **sensorów** i **komend** po stronie backendu, oczyszczony z powiązań z warstwą prezentacji.

### Co świadomie porzucamy z `SouRCE` v1

* **Kontrolery JavaFX i sztywne sceny `.fxml`** — zastąpione deklaratywnymi widokami w przeglądarce.
* **`ThreadManager`** — ręczne kolejkowanie odświeżeń GUI jest zbędne przy reaktywnym frontendzie Vue 3.
* **`Notification` i `Skin`** — nieużywane funkcjonalności.
* **`Speech` (TTS)** — porzucone po stronie backendu (ewentualna realizacja w przyszłości po stronie przeglądarki).
* **Klasy sensorów powiązane z jednostkami lub zachowaniem UI** (`SettingsSensor`, `ByteSensor`, `CompositeBitSensor`) —
  model domenowy sensorów odpowiada wyłącznie za ekstrakcję wartości z protokołu (bez mnożenia klas pod jednostki
  fizyczne, formatowanie czy wysyłanie komend, które wydzielono do osobnego modułu).

### Główne zasady projektowe

1. **Separacja danych od prezentacji:** katalogi sensorów i komend definiują wyłącznie kontrakt protokołowy — nie wiedzą
   nic o układzie ekranu, zakładkach ani widgetach.
2. **Konfigurowalność bez rekompilacji:** sensory, komendy i profile widoków konfigurowane są wyłącznie w plikach JSON
   na backendzie (`backend/Configs/`); zmiana profilu stanowiska nie wymaga przebudowy aplikacji.
3. **Offline-first:** aplikacja musi działać niezawodnie w warunkach poligonowych bez dostępu do internetu (brak
   zewnętrznych CDN, zdalnych fontów czy skryptów w runtime).
4. **Priorytet backendu i kontraktów:** w pierwszej kolejności domykany jest spójny, przetestowany backend i kontrakty
   komunikacyjne, a następnie docelowa warstwa widoków UI.

---

## 2. Architektura komunikacji

### Warstwa sprzętowa i binarna

Rzeczywisty tor komunikacji nie łączy aplikacji bezpośrednio z rakietą po kablu:
`OBC <- LoRa -> odbiornik (stacja naziemna) <- port szeregowy (UART 8N1) -> Backend`

* Kontrakt binarny definiuje plik `proto/frames.proto` (czysty Protocol Buffers, bez gRPC): główny komunikat `LoRaFrame`
  z `oneof frame` (`MCBFrame`, `TanwaFrame`, `AppFrame`).
* Ramki czasowe z OBC używają lekkich pól `uptime_ms` i `flight_time_ms` zamiast ciężkiego `google.protobuf.Timestamp`.

### Docelowe trzy kanały Backend <-> Frontend

```mermaid
flowchart LR
    OBC["OBC / Stacja naziemna (LoRa + UART 8N1)"]
    SPM["Transport UART (ograniczony bufor I/O)"]
    PB["Parser ramek LoRa / Protobuf (proto/frames.proto)"]
    REG["Rejestr sensorów (ISensorRegistry)"]
    CMD["Moduł komend"]
    CFG["backend/Configs (SensorConfig, CommandConfig, views*.json)"]
    HUB["SignalR Hub (WebSockets)"]
    API["HTTP GET (widoki, komendy, wytyczne)"]
    PINIA["Pinia Store (płaski słownik Record)"]
    UI["Vue 3 Layout Renderer (component :is)"]

    OBC -->|"Binarny Protobuf"| SPM
    SPM -->|"Strumień z backpressure"| PB
    PB -->|"Aktualizacja stanu"| REG
    REG -->|"Atomowy snapshot (do 10 Hz)"| HUB
    HUB -->|"OnTelemetry"| PINIA
    PINIA -->|"Granularna reaktywność"| UI

    CFG -->|"Walidacja na starcie + JSON"| API
    API -->|"Układ i metadane widoków"| UI
    API -->|"Inicjalizacja store"| PINIA

    UI -->|"SendCommand (SignalR RPC)"| HUB
    HUB --> CMD
    CMD -->|"AppFrame / StandardCommand"| SPM
    SPM -->|"Uplink"| OBC
```

1. **Konfiguracja i layout (`HTTP GET`, jednorazowo przy starcie):** backend serwuje aktywny profil widoków
   (`views*.json` jako nienaruszony JSON bez duplikowania DTO stylów w C#) oraz katalog komend. Docelowa edycja układu z
   UI zapisuje zwalidowany plik na backendzie i powiadamia klientów przez SignalR.
2. **Telemetria czasu rzeczywistego (`SignalR`, `<= 10 Hz`):** przesyłane są płaskie pary `sensorName -> value` z
   atomowego snapshotu stanu, bez metadanych UI i bez narzutu struktury ramek Protobuf (z otwartą drogą do binarnego
   MessagePack i delta updates).
3. **Komendy (`SignalR RPC`):** frontend wywołuje komendę po identyfikatorze i opcjonalnym payloadzie; backend
   weryfikuje ją w katalogu i buduje ramkę binarną (`AppFrame`) lub tekstową (`StandardCommand`) wysyłaną przez port
   szeregowy.

---

## 3. Model domenowy i konfiguracja (Backend)

Solucja backendowa (.NET 10, `SouRCE_v2.slnx`) przyjmuje strukturę modularną (*feature-sliced*): `backend/<Moduł>/` z
dedykowaną rejestracją DI dla modułu, bez sztucznego wymuszania pustych podwarstw w małych modułach. Wszystkie
konfiguracje modułów muszą przechodzić walidację **fail-fast przy starcie** backendu.

### 3.1. Sensory (`backend/Sensors/`)

* **Minimalny model ekstrakcji wartości:**
    * `ValueSensor`: reprezentuje pojedynczą nazwaną wartość telemetryczną — celowo minimalny, bez jednostek fizycznych,
      zakresów i progów alarmowych (metadane prezentacyjne i skalowanie UI należą do plików widoków `views*.json`).
    * `CompositeSensor`: rozbija 32-bitowe pole bitowe `fixed32` (`uint`, bity `[0..31]`, bit `0` = LSB) na nazwane pola
      potomne (`BitFieldSensor` + `BitRange`). Nie wymaga definiowania nieużywanych bitów; odrzuca duplikaty nazw i
      nakładające się zakresy bitowe.
    * Model nie wprowadza sztywnego zakazu dodawania nowych typów domenowych w przyszłości (np. kalibracji czy typów
      nieliczbowych), o ile nie łamie zasady separacji od jednostek i UI.
* **Wariantowe DTO (`SensorDto`):** niemutowalne `record` z `required` właściwościami (`System.Text.Json`) zamiast
  struktur „wszystko-nullable”.
* **Rejestr i spójność międzywątkowa (`ISensorRegistry`):** wiąże klucze pól Protobuf z definicjami sensorów i
  udostępnia płaski snapshot wartości dla warstwy rozgłaszania. Zamiast współdzielenia niezabezpieczonych, mutowalnych
  referencji obiektów między wątkami, odczyt stanu na styku parsera UART i wysyłki musi być **atomowy i bezpieczny
  wątkowo** (brak data race'ów oraz rozdartych ramek w `GetSnapshot()`).

### 3.2. Transport szeregowy (`backend/SerialPortMonitor/`)

* **Rozdzielenie odpowiedzialności:** abstrakcja pojedynczego połączenia (`IDataProvider` / monitor portu) jest
  odseparowana od singletonowego zarządcy puli portów (`ISerialPortManager`), który odpowiada za wykrywanie urządzeń i
  cykl życia połączeń.
* **Ograniczony bufor I/O i zasoby OS:** strumień między odczytem z portu szeregowego a parserem musi korzystać z
  ograniczonego bufora z jawną polityką przepełnienia (`BoundedChannel` / `System.IO.Pipelines` — nigdy
  `CreateUnbounded`, by wykluczyć OOM i wyświetlanie opóźnionej telemetrii). Uchwyty systemowe (`SerialPort`, pętle
  odczytu) muszą być jawnie i deterministycznie zwalniane (`IDisposable` / `IAsyncDisposable`).

### 3.3. Parser i generowanie Protobuf (`proto/frames.proto`, `backend/Protobuf/`)

* Stanowy parser (`LoRaParser<T>` / `ProtobufParser`) odpowiada za ramkowanie strumienia bajtów
  (`[startByte][length][payload][checksum]`), weryfikację sumy kontrolnej z throttlingiem logów błędów oraz dekodowanie
  `LoRaFrame`.
* Kod C# (`backend/Protobuf/Frames.cs`) jest generowany wyłącznie z `proto/frames.proto` przy użyciu `protoc` (skrypt
  `backend/generate_proto.sh`) — bez ręcznych edycji i bez ukrytej magii w MSBuild.

### 3.4. Komendy (`backend/Commands/`)

* Moduł komend podlega temu samemu standardowi *feature-sliced*, walidacji fail-fast i czystego JSON-a co `Sensors`:
  konfiguracja leży w `backend/Configs/CommandConfig.json` (bez komentarzy `//` i bez zaszłości z JavaFX typu
  `destinationControllerNames`).
* Obsługuje dwa warianty komend:
    * **Komendy LoRa (`AppFrame` / `protobuf`):** identyfikowane przez urządzenie docelowe, podsystem, kod komendy oraz
      opcjonalny `payload`.
    * **Komendy tekstowe stacji naziemnej (`StandardCommand` / `standard`):** np. komendy lokalne odbiornika
      (`"GS;NOW"`).
* **Kontrakt Frontend <-> Backend (biała lista + podgląd):** `backend/Configs/CommandConfig.json` pozostaje jedynym
  źródłem prawdy i białą listą bezpieczeństwa — wysyłka przez SignalR RPC przekazuje wyłącznie `commandId` oraz
  opcjonalny `payload`. Jednocześnie `GET /api/commands` udostępnia frontendowi metadane protokołowe (`device`,
  `system`, `command` lub `value`, `description`, domyślny `payload` oraz flagę `isFinal`) na potrzeby podglądu, modalu
  potwierdzenia i diagnostyki.
* **Brak trybów UI w katalogu komend:** tryb prezentacji przycisku (np. dawne `OPEN` / `CLOSE` / `INPUT_COMMAND`),
  obecność pola tekstowego i wariant wizualny należą wyłącznie do definicji widgetu/przycisku w `views*.json`, a nie do
  `CommandConfig.json`. Flagę `isFinal` (wymuszającą dodatkowe potwierdzenie operatora przy akcjach krytycznych)
  zachowujemy jako właściwość domenową komendy.

### 3.5. Pliki konfiguracyjne i profile (`backend/Configs/`)

Wszystkie konfiguracje (`SensorConfig.json`, `CommandConfig.json`, profile widoków `views*.json`) przechowywane są
wyłącznie po stronie backendu w `backend/Configs/` (odrzucono trzymanie konfiguracji układu na froncie). Pozwala to
otwierać różne stanowiska operatorskie (tankowanie, odzysk, dyrektor lotu) w przeglądarce bez lokalnej konfiguracji
klienta.

---

## 4. Deklaratywne widoki i architektura Frontendu (Vue 3 + TypeScript + Pinia)

* **Odwrócenie zależności:** definicje sensorów i komend nie wskazują widoków; to plik widoku (`views*.json`) podpina
  komponenty UI pod `sensorId` i `commandId` oraz definiuje jednostki, zakresy i progi wizualne.
* **Podział obszarów UI:**
    * **Zakładki systemowe (built-in):** stałe widoki techniczne (`Settings`, `Connection`, `Diagnostics` / `Logs`).
    * **Zakładki misji (dynamiczne):** definiowane w JSON-ie (`Recovery arm`, `Filling`, `Pressurizing`,
      `Flight monitor`, `Test` itp.).
    * **Obszary globalne:** elementy stale widoczne niezależnie od aktywnej zakładki (np. dolny pasek kluczowych zaworów
      i statusu łączności).
* **Planowany katalog widgetów:** `metric-tile`, `actuator-row` / `valve-table` (z obsługą potwierdzenia `IsFinal`),
  `command-input` / `command-list`, `indicator-group`, `chart-tile` (wykres live z buforem historii i instancją wykresu
  poza głęboką reaktywnością Vue — `shallowRef` / `markRaw` — oraz z wyłączonymi animacjami przejść), `map-widget` (GPS
  z kafelkami offline).
* **Wizualizacja rozkładu przestrzeni:**

```text
+-----------------------------------------------------------------------------+
| TopNavBar                                                                   |
| [Recovery arm] [Filling] [...]       |       [Connection] [Settings] [Logs] |
|   (zakładki misji — z views*.json)   |          (zakładki systemowe)        |
+-----------------------------------------------------------------------------+
| DynamicMissionView (/mission/:viewId) — CSS Grid / Flexbox                  |
|                                                                             |
|  +-- split-columns / grid -----------------------------------------------+  |
|  |  +-- vertical-stack ----------------+  +-- chart-tile (row-span: 2) -+ |  |
|  |  | [Przycisk A]  (o) Indicator A    |  |                             | |  |
|  |  +----------------------------------+  |         Wykres B            | |  |
|  |  +-- vertical-stack ----------------+  |  (wysokość dopasowana do    | |  |
|  |  | [Przycisk B]  (o) Indicator C    |  |   łącznej wysokości lewej   | |  |
|  |  +----------------------------------+  |   kolumny)                  | |  |
|  |                                        +-----------------------------+ |  |
|  +------------------------------------------------------------------------+ |
+-----------------------------------------------------------------------------+
| GlobalBar (bottomBar — stały na każdej zakładce)                            |
| (o) eth vent   (o) ox main   (o) ox v eth m   (o) n2 vent   (o) dump arm    |
+-----------------------------------------------------------------------------+
```

* **Układ (Layout Engine):** wariant hybrydowy (rekurencyjne drzewo `split-columns`, `vertical-stack`, `grid` oraz liść
  `widget` z pojedynczym `id` na węźle układu) oparty o natywny **CSS Grid / Flexbox** (niezależny od UI kita, z
  naturalnym wsparciem rozciągania na wiele wierszy `row-span`) i renderowany przez rejestr komponentów
  `<component :is="..." />` (dla 2–3 lokalnych wariantów dopuszczalny jawny `v-if` dla prostszego kodu i lepszego
  zawężania typów). *Dokładny schemat `LayoutNode` / `WidgetConfig` ma obecnie status roboczy i nie jest jeszcze
  zamrożony.*
* **Wrappery domenowe:** kontrolki niosące logikę stacji naziemnej (np. przycisk wysyłający komendę z obsługą `isFinal`
  i blokadą offline czy modal potwierdzenia) zamykamy we własnych wrapperach domenowych; nie tworzymy pustych wrapperów
  1:1 przepisujących API komponentów UI kita na widokach systemowych.
* **Stan w Pinii (Setup Stores, symetria do backendu):** stan podzielony domenowo na płaskie, serializowalne store'y:
    * `sensors` — płaski słownik odczytów (`Record<string, number>`) inicjalizowany dynamicznie z danych backendu, bez
      reaktywnych klas OOP `Sensor`/`CompositeSensor`,
    * `connections` — status łącza i ostatni błąd (odseparowany od odczytów telemetrycznych),
    * `commands` — katalog komend (`Record<string, CommandDefinition>`) oraz stan potwierdzeń dla `isFinal`,
    * `layout` — aktywny profil widoków (`views*.json`) i obszary globalne.

---

## 5. Wymagania niefunkcjonalne, lekcje z v1 i Deployment

1. **Odporność parsera UART:** w przeciwieństwie do v1 (`available()` + `sleep(1)`), parser musi być w pełni stanowy i
   odporny na fragmentację ramek, szum radiowy, błędy CRC oraz fizyczne odłączenie konwertera USB-UART.
2. **Atomowość snapshotu telemetrii:** odczyt stanu dla warstwy SignalR nie może mieszać częściowo zaktualizowanych pól
   z tej samej ramki ani blokować odczytu z portu szeregowego.
3. **Kompatybilność z Linux (Ubuntu / Raspberry Pi):** weryfikacja `System.IO.Ports` na docelowych konwerterach
   USB-UART; granica `IDataProvider` izoluje resztę systemu na wypadek wymiany biblioteki transportowej.
4. **Asynchroniczny zapis lotu:** logowanie odebranych ramek do lokalnej bazy danych musi działać asynchronicznie w tle
   (osobny konsument ograniczonego bufora), nigdy nie blokując odbioru UART ani wysyłki SignalR.
5. **Rozszerzenia opcjonalne:** ewentualny model 3D rakiety wyłącznie w standardzie webowym `glTF/GLB` (zamiast `.3DS`);
   ewentualny fizyczny panel przełączników GPIO na Raspberry Pi przez `System.Device.Gpio` (`libgpiod`) z walidacją
   unikalności pinów na starcie.
6. **Deployment:** głównym modelem wdrożenia jest konteneryzacja **Docker** (`backend/Dockerfile`, praca w sieci
   lokalnej / offline na poligonie). Pakowanie aplikacji w **Electron** traktowane jest wyłącznie jako niskopriorytetowa
   opcja w przyszłości.

---

## 6. Skrócony Rejestr Decyzji (ADR) i Otwarte kwestie

| ID          | Decyzja                                                                                                                                                                                                                                                                                                                                                                                                                                                       | Status                   |
|:------------|:--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|:-------------------------|
| **ADR-001** | **Anti-Cargo-Cult AI & Read-Only `SouRCE`:** prawo do kwestionowania nieoptymalnych lub niebezpiecznych wątkowo wzorców w zastanym kodzie; pytanie użytkownika przy niejednoznacznościach, zmianach architektonicznych i nowych bibliotekach; bezwzględny zakaz edycji repozytorium `SouRCE` v1.                                                                                                                                                              | Obowiązuje (`AGENTS.md`) |
| **ADR-002** | **Komunikacja dwuwarstwowa i `protoc`:** czysty Protobuf (bez gRPC) na torze `OBC <- LoRa -> odbiornik <- UART -> Backend` z jawną generacją `Frames.cs` przez `protoc` (`backend/generate_proto.sh`); `SignalR` (`<= 10 Hz` + RPC) oraz `HTTP GET` na styku Backend <-> Frontend.                                                                                                                                                                            | Zatwierdzone             |
| **ADR-003** | **Frontend Vue 3 + TypeScript + Pinia:** `<script setup lang="ts">` z typowanymi `defineProps`/`defineEmits`; płaskie Setup Stores podzielone domenowo (`sensors`, `connections`, `commands`, `layout`); Layout Engine na natywnym CSS Grid/Flexbox (niezależny od UI kita) renderowany przez `<component :is="...">`; wrappery domenowe wyłącznie dla kontrolek z logiką GCS; wykresy live poza głęboką reaktywnością Vue (`shallowRef`/`markRaw`).          | Zatwierdzone             |
| **ADR-004** | **Centralne konfiguracje i profile w `backend/Configs/`:** odwrócenie zależności z v1; wszystkie pliki JSON (`SensorConfig.json`, `CommandConfig.json`, `views*.json`) wyłącznie na backendzie z walidacją fail-fast na starcie; brak pól i trybów UI (`destinationControllerNames`, `OPEN`/`CLOSE`/`INPUT_COMMAND`) w plikach sensorów i komend; wykonanie komend bezpiecznie po `commandId` z podglądem metadanych protokołowych przez `GET /api/commands`. | Zatwierdzone             |
| **ADR-005** | **Minimalny model sensorów i atomowy snapshot:** odrzucenie klas sensorów pod jednostki i UI z v1 (`ValueSensor` minimalny, `CompositeSensor` dla pól bitowych `0..31`; jednostki i progi w `views*.json`); wariantowe `record` DTO z `required`; bezpieczny wątkowo, atomowy odczyt snapshotu zamiast współdzielenia mutowalnych referencji między wątkami.                                                                                                  | Zatwierdzone             |
| **ADR-006** | **Separacja transportu UART i ograniczone bufory I/O:** rozdzielenie pojedynczego połączenia od zarządcy puli portów (`ISerialPortManager`); przekazywanie danych wyłącznie przez ograniczony bufor z jawną polityką przepełnienia (`BoundedChannel` / `System.IO.Pipelines`) oraz deterministyczne zwalnianie uchwytów OS.                                                                                                                                   | Zatwierdzone             |
| **ADR-007** | **Tooling, Deployment i odrzucenie MongoDB:** solucja w formacie `SouRCE_v2.slnx`; główny deployment przez **Docker** (offline-first, Electron wyłącznie jako ewentualna opcja); ostateczne odrzucenie **MongoDB** na rzecz lekkiego, lokalnego silnika bazy danych do zapisu lotu.                                                                                                                                                                           | Zatwierdzone             |

### Otwarte kwestie architektoniczne

1. **Wybór UI kita oraz biblioteki wykresów live:** frontend znajduje się na bardzo wczesnym etapie (~2% — bazowy
   szkielet Vue 3 + Pinia + Router). `Vuetify` oraz `Chart.js` stanowią jedynie wstępne kandydatury z researchu —
   docelowy wybór lekkiego UI kita (lub własnych komponentów) oraz wysokowydajnej biblioteki wykresów czasu
   rzeczywistego pozostaje otwarty przed rozpoczęciem właściwych prac nad warstwą UI.
2. **Wybór lokalnego silnika bazy danych do zapisu lotu:** po odrzuceniu MongoDB do rozstrzygnięcia pozostaje docelowy,
   działający w pełni offline silnik do asynchronicznej rejestracji telemetrii i przebiegu misji (np. wbudowany `SQLite`
   w trybie `WAL` vs konteneryzowany `TimescaleDB` / PostgreSQL).
