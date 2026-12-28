# Automotive HMI Infotainment System (Unity / VR)

Prototipo di sistema **HMI (Human-Machine Interface)** per l'infotainment di bordo, progettato per l'integrazione in ambiente **Realtà Virtuale (VR)** e sviluppato in **Unity (C#)** con animazioni UI gestite tramite **DOTween**.

Realizzato come progetto per il corso di **Laboratorio di Realtà Virtuale e Realtà Aumentata 2** — Università degli Studi di Perugia.

![Unity](https://img.shields.io/badge/Engine-Unity%20(C%23)-000000?logo=unity)
![UI](https://img.shields.io/badge/UI-TextMeshPro%20%2B%20DOTween-00B4D8)
![Architecture](https://img.shields.io/badge/Architecture-Feature%20Objects%20%7C%20Event--Driven-2EA043)
![License](https://img.shields.io/badge/License-MIT-blue)

---

## Indice

- [Panoramica del progetto](#panoramica-del-progetto)
- [Demo e screenshot](#demo-e-screenshot)
- [Moduli e funzionalità](#moduli-e-funzionalità)
- [Architettura software](#architettura-software)
- [Design Pattern](#design-pattern)
- [Decisioni tecniche e bug risolti](#decisioni-tecniche-e-bug-risolti)
- [Asset audio e copyright](#asset-audio-e-copyright)
- [Requisiti e installazione](#requisiti-e-installazione)
- [Come aggiungere una nuova app](#come-aggiungere-una-nuova-app)
- [Controlli di debug e file legacy](#controlli-di-debug-e-file-legacy)
- [Limiti attuali e roadmap](#limiti-attuali-e-roadmap)
- [Licenza](#licenza)

---

## Panoramica del progetto

L'obiettivo del progetto è evitare il classico **God Object** (un unico `MonoBehaviour` monolitico che gestisce UI, logica, audio, navigazione e telemetria) adottando un'architettura **modulare a Feature Objects**:

- Un **`Core/`** infrastrutturale leggero, quasi interamente in C# puro e privo di riferimenti incrociati trascinati manualmente nell'Inspector.
- **7 moduli operativi autonomi**, ciascuno diviso in una classe di logica (`*Feature`, derivata da `BaseFeature`) e una classe di presentazione grafica (`*Behaviour`, derivata da `BaseMonoBehaviour<TFeatureInternal>`).
- Comunicazione **event-driven** a due livelli distinti:
  - **Canale interno** (`View → propria Feature`): normali `event Action` di C#.
  - **Canale cross-modulo** (`Feature → altre Feature`): bus tipizzato **`IBroadcaster`** (pattern Observer / Publish-Subscribe) per garantire *zero-coupling* tra i moduli.

---

## Demo e screenshot

| MediaPlayer & SideBar | Navigation (E45) | Telemetry (`SPORT` / Redline) | Settings & BrightnessOverlay |
| :---: | :---: | :---: | :---: |
| ![MediaPlayer](docs/screenshots/mediaplayer.png) | ![Navigation](docs/screenshots/navigation.png) | ![Telemetry](docs/screenshots/telemetry.png) | ![Settings](docs/screenshots/settings.png) |

---

## Moduli e funzionalità

Il sistema implementa **7 moduli operativi** (4 app navigabili nel pannello centrale + 3 moduli persistenti di sistema/utility), oltre a un componente UI standalone per il riordino del dock e a un tool di Editor Scripting.

### 4 app navigabili

| Modulo | Descrizione |
| :--- | :--- |
| **`Menu`** | Dock inferiore persistente con 4 pulsanti (`Musica`, `Navigatore`, `Telemetria`, `Impostazioni`) e supporto opzionale a una schermata Home. Evidenzia l'app attiva (ciano) rispetto alle inattive (grigio scuro) con feedback `DOPunchScale` e pubblica `ChangeAppEvent`. Include il componente **`ReorderableAppButton.cs`** per riordinare le icone via drag-and-drop orizzontale. |
| **`MediaPlayer`** | Riproduttore musicale con un singolo `AudioSource`, playlist locale, `PLAY`/`PAUSA`, skip circolare (`<<`/`>>`), slider sincronizzato con scrubbing manuale e animazione della copertina in `LoopType.Yoyo`. Mantiene la **riproduzione attiva in background** quando si cambia app grazie a `CanvasGroup`. Include un fallback simulato (~20s) in assenza di `AudioClip`. |
| **`Navigation`** | Mappa interattiva della tratta **E45 (Gubbio–Perugia)** con cornice `RectMask2D` e barra `LiveTrafficHUD` generata via codice (`-`, `+`, `[RICALCOLA]`). Supporta zoom (`1f–2.5f`) tramite pulsanti, rotellina e doppio click (`1f ↔ 1.65f`), trascinamento confinato ai bordi con auto-zoom, ETA dinamico (`34 min` ECO / `26 min` SPORT) e commutazione offline (`OFFLINE \| Mappa Cache E45`). |
| **`Telemetry`** | Simulazione asincrona del motore (`StartMockEngine`, tick ogni `100 ms`) con velocità, marce (`1–6`), contagiri circolare (`_maxRpm = 8000f`) e toggle `ECO`/`SPORT`: `ECO` (`130 km/h`, base `800` RPM) vs `SPORT` (`215 km/h`, base `2800` RPM, clamp `7900` RPM). Superati i `6000` RPM si attiva la redline (Rosso Corsa HDR + effetto shake). |

### 3 moduli di sistema / utility

| Modulo | Descrizione |
| :--- | :--- |
| **`SideBar`** | Barra laterale persistente basata su un'unica `TextMeshProUGUI` in Rich Text: mostra orologio, stato connettività `4G`/`Offline` (reso cliccabile via codice aggiungendo `Button` con `raycastTarget = true`), badge `[ECO]`/`[SPORT]` e mini-widget `ON AIR` con titolo del brano estratto dinamicamente. |
| **`Toast`** | Sistema centralizzato di notifiche pop-up animato tramite DOTween `Sequence` (`0.3s` in → durata `2.0s`/`2.5s` → `0.3s` out). Ascolta `ChangeAppEvent` e `ShowToastEvent` e resta sempre in primo piano (`SetAsLastSibling()`). |
| **`Settings`** | Pannello preferenze con tab `Audio` e `Display`, persistenza su `PlayerPrefs` (`Dashboard_Volume`, `Dashboard_Brightness`) e slider sincronizzati con `SetValueWithoutNotify()`. Regola la luminosità globale tramite **`BrightnessOverlay`**, un pannello nero creato via codice su un `Canvas` dedicato (`overrideSorting = true`, `sortingOrder = 999`, **senza `GraphicRaycaster`** e con `raycastTarget = false`). |

### Componenti extra e tooling

- **`ReorderableAppButton.cs`:** script autonomo (`IBeginDragHandler`, `IDragHandler`, `IEndDragHandler`) applicato ai bottoni del dock; totalmente isolato da `MenuFeature` e `IBroadcaster`.
- **Feature Generator (`Editor/`):** script di Editor Scripting che genera automaticamente la struttura base (`*Feature` e `*Behaviour`) per nuovi moduli.

---

## Architettura software

### Struttura indicativa delle cartelle (`Assets/Scripts/`)

```text
Assets/Scripts/
├── Core/
│   ├── Client.cs                 # Entry point, Singleton, MainCanvas, boot sequenziale
│   ├── Locator.cs                # Service Locator tipizzato (C# puro, fail-fast)
│   ├── Broadcaster.cs            # Event Bus (IBroadcaster / Observer)
│   ├── BaseFeature.cs            # Classe base logica in C# puro + marker interface
│   ├── BaseMonoBehaviour.cs      # Classe base UI Unity (Initialize -> ManagedAwake)
│   ├── ChangeAppEvent.cs         # Evento cambio app attiva
│   ├── VolumeChangeEvent.cs      # Evento variazione volume master
│   ├── NetworkErrorEvent.cs      # Stub legacy (tasto debug T)
│   ├── SpeedUpdateEvent.cs       # Stub legacy (tasto debug W)
│   └── TelemetryDataEvent.cs     # Stub legacy (vecchia simulazione)
├── Services/
│   └── ConnectivityService.cs    # Stato rete _isConnected e ToggleConnection()
├── Features/ (o cartelle dedicate per modulo)
│   ├── Menu/                     # MenuFeature, MenuBehaviour
│   ├── MediaPlayer/              # MediaPlayerFeature, MediaPlayerBehaviour
│   ├── Navigation/               # NavigationFeature, NavigationBehaviour
│   ├── Telemetry/                # TelemetryFeature, TelemetryBehaviour
│   ├── SideBar/                  # SideBarFeature (+ eventi Track/DriveMode/Connectivity), SideBarBehaviour
│   ├── Toast/                    # ToastFeature, ToastBehaviour
│   └── Settings/                 # SettingsFeature, SettingsBehaviour
├── UI/
│   └── ReorderableAppButton.cs   # Drag-and-drop autonomo per i tasti del dock
├── Mock/
│   ├── MockEngine.cs             # Iterazione precedente (static event)
│   └── VehicleDataSimulator.cs   # Iterazione precedente (TelemetryDataEvent per frame)
└── Editor/
    └── FeatureGenerator.cs       # Generatore scaffold per nuovi moduli
```

*(Adatta i nomi delle sottocartelle sopra se nel tuo progetto sono organizzate diversamente.)*

### I 5 file portanti di `Core/`

1. **`Client.cs`:** unico Singleton persistente (`DontDestroyOnLoad`).
   - In `Awake()` crea tre registri `Locator` (`Services`, `Features`, `Controllers` vuoto e predisposto per controller VR) e registra `IBroadcaster` in `Services`.
   - In `Start()` memorizza il riferimento al `Canvas` principale in **`MainCanvas`** e avvia `InitFeatures()` (`async void`), caricando **in sequenza cooperativa sul main thread** i 7 Prefab tramite `Resources.LoadAsync`:
     `1. MediaPlayer → 2. Menu → 3. Toast → 4. Telemetry → 5. Settings → 6. Navigation → 7. SideBar`.
     Le prime 6 Feature sono registrate in `Client.Features`, mentre `SideBarFeature` è istanziata direttamente come barra persistente.
   - In `Update()` legge il New Input System con guardia `if (Keyboard.current == null) return;` per sicurezza in ambiente VR.
2. **`Locator.cs`:** registro in C# puro basato su `Dictionary<Type, object>` con logica *fail-fast* (`Exception` su chiave mancante o duplicata, mai `null`). Applica il principio di **Dependency Inversion (DIP)** registrando e recuperando servizi tramite interfaccia (`typeof(T)`).
3. **`Broadcaster.cs`:** implementa `IBroadcaster` con `Dictionary<Type, Delegate>` (`Action<T>`). In `Remove<T>` ripulisce la chiave quando non restano ascoltatori; in `Broadcast<T>` itera **`GetInvocationList()`** dentro un **`try/catch`** con `Debug.LogError`, isolando eventuali errori di un singolo subscriber e lavorando su uno snapshot immutabile del delegato.
4. **`BaseFeature.cs`:** classe astratta in C# puro (zero `using UnityEngine`). Riceve `Client` tramite Constructor DI (`protected readonly _client`) e definisce le interfacce base `IFeature` e `IFeatureInternal : IFeature`.
5. **`BaseMonoBehaviour<TFeatureInternal>`:** vincolo generico su `IFeatureInternal`. `Initialize(this)` assegna `_feature`, imposta `_isInitialized = true` e **solo dopo** chiama `ManagedAwake()`, sostituendo l'`Awake()` nativo di Unity.

### Flusso dati ed eventi cross-modulo

```text
Input utente (View / *Behaviour)
   └─► event Action locale (C# nativo)
         └─► Logica di dominio (*Feature)
               └─► IBroadcaster.Broadcast<T>(payload)
                     └─► Altre *Feature iscritte ─► Aggiornamento View con DOTween
```

| Evento | Emesso da | Scopo principale |
| :--- | :--- | :--- |
| `ChangeAppEvent` | `Menu` | Mostra l'app selezionata, nasconde le altre, riallinea `Navigation` e mostra Toast (`2.0s`). |
| `TrackChangeEvent` | `MediaPlayer` | Aggiorna il mini-widget `ON AIR` nella `SideBar` (stato Play/Pausa e titolo traccia). |
| `DriveModeChangeEvent` | `Telemetry` | Aggiorna badge `[ECO]`/`[SPORT]` su `SideBar` e ETA (`34`/`26 min`) su `Navigation`. |
| `ConnectivityChangeEvent` | `SideBar` | Commuta `Navigation` tra live e modalità offline (`OFFLINE \| Mappa Cache E45`). |
| `VolumeChangeEvent` | `Settings` | Propaga la variazione del volume verso `_audioSource.volume` in `MediaPlayer`. |
| `ShowToastEvent` | Più moduli | Richiede la visualizzazione di una notifica temporizzata al modulo `Toast`. |

---

## Design Pattern

| Stato | Pattern | Applicazione / Motivazione |
| :--- | :--- | :--- |
| **Pieno** | **Singleton** | `Client` come unico punto di accesso globale e ciclo di vita persistente. |
| **Pieno** | **Service Locator** | `Locator` (`Services`, `Features`, `Controllers`) per accesso *pull* tramite interfaccia (DIP). |
| **Pieno** | **Dependency Injection** | Passaggio *push* delle dipendenze obbligatorie in `BaseFeature(Client)` e `view.Initialize(this)`. |
| **Pieno** | **Observer (Pub/Sub)** | `IBroadcaster` / `Broadcaster` per comunicazione 1-a-molti disaccoppiata. |
| **Pieno** | **Component** | Composizione modulare di Prefab, `CanvasGroup`, `RectMask2D`, overlay runtime e `ReorderableAppButton.cs`. |
| **Parziale** | **Factory** | Centralizzata in `Client.InitFeatures()` senza introdurre una classe Factory separata. |
| **Ispirato** | **MVC** | Separazione logica/UI (`*Behaviour` come View, `*Feature` come logica/controllo, stato distribuito tra campi, payload e `PlayerPrefs`). |
| **Escluso** | **State** | Stati binari (`Play`/`Pausa`, `ECO`/`SPORT`, `4G`/`Offline`) gestibili con semplici booleani senza over-engineering. |
| **Escluso** | **Command** | Non sono richiesti undo/redo, macro o code di esecuzione. |
| **Escluso** | **Flyweight** | Solo 7 moduli istanziati una volta ciascuno (nessuna necessità di cache condivisa massiva). |
| **Escluso** | **MVVM** | Aggiornamento UI esplicito tramite eventi e callback, senza layer di data binding reattivo. |
| **Escluso** | **Blackboard** | `Broadcaster` smista messaggi istantanei senza conservare uno stato globale interrogabile da agenti IA. |
| **Escluso** | **DOD** | Su una UI event-driven con 7 moduli non sussistono colli di bottiglia da cache CPU. |

---

## Decisioni tecniche e bug risolti

- **Risoluzione del bug `FindAnyObjectByType<Canvas>()` (`MainCanvas`):** `SettingsFeature` (5ª in boot) crea il secondo `Canvas` per `BrightnessOverlay` (`sortingOrder = 999`, **senza `GraphicRaycaster`**). Successivamente `Navigation` (6ª) e `SideBar` (7ª) chiamavano `Object.FindAnyObjectByType<Canvas>()`, che con più `Canvas` in scena poteva restituire l'overlay, bloccando zoom, drag, ricalcolo, tasto `4G` e nascondendo i `Toast` sotto `sortingOrder = 999`. Il problema è stato risolto alla radice salvando **`MainCanvas`** in `Client` **prima** di istanziare le Feature e iniettando `_client.MainCanvas`.
- **Inizializzazione sicura rispetto a `Awake()`:** `Object.Instantiate()` esegue immediatamente `Awake()` prima che `_feature` sia assegnato. Delegare il setup a `ManagedAwake()`, invocato solo al termine di `Initialize(this)`, elimina le `NullReferenceException`.
- **Audio persistente in background:** mentre le altre 3 app disattivano il proprio `GameObject` alla chiusura, `MediaPlayerBehaviour.Hide()` mantiene vivo il `GameObject` agendo esclusivamente su `CanvasGroup` (`alpha = 0`, `interactable = false`, `blocksRaycasts = false`), così `AudioSource` e `Update()` non si fermano.
- **Playlist circolare senza indici negativi:** lo skip indietro usa `(_currentTrackIndex - 1 + len) % len` (solo se `_progressBar.value <= 10f`, altrimenti riavvia il brano corrente) per evitare il resto negativo di C# quando si passa dall'indice `0` all'ultima traccia.
- **Gestione animazioni e input puliti:** `DOKill()` previene sovrapposizioni da spam-click; `DOKill(true)` sullo shake della redline mantiene dritto il testo; `SetValueWithoutNotify()` evita loop ricorsivi sugli slider (`onValueChanged`); `activeInHierarchy` evita ridisegni della mappa quando nascosta; il doppio `SetAsLastSibling()` garantisce che `Toast` (nato 3°) resti sempre davanti a `SideBar` (nata 7ª).
- **Oscuramento leggibile e non bloccante:** `BrightnessOverlay` scala l'opacità con `(1f - Mathf.Clamp01(brightness)) * 0.88f` (massimo effettivo `0.792` con luminosità clampata in `[0.1f, 1f]` al riavvio), impedendo lo schermo completamente nero e lasciando passare tutti i click.
- **Perché DOTween:** per micro-interazioni UI dinamiche guidate da eventi (`DOFade`, `DOScale`, `DOPunchScale`, `Sequence`, `DOKill()`), DOTween evita controller rigidi di `Animator` e il boilerplate manuale di `Coroutine`, restando confinato esclusivamente nelle View e in `ReorderableAppButton`.

---

## Asset audio e copyright

Per motivi di copyright, **nessun file audio commerciale (`.mp3`, `.wav`, `.ogg`) e nessuna copertina protetta** sono inclusi in questa repository pubblica:

- Il componente nativo **`AudioSource`** e tutta la logica di `MediaPlayerBehaviour.cs` sono **pienamente presenti e funzionanti**.
- Quando l'array `_audioClips` è vuoto nell'Inspector, il riproduttore attiva automaticamente la **modalità simulata** (barra di avanzamento di ~20 secondi con cambio traccia automatico e sincronizzazione con `SideBar` e `Toast`).
- Per testare con audio reale in locale, importa nel progetto brevi tracce *royalty-free* o con licenza CC0 e assegnale all'array `_audioClips` del Prefab `MediaPlayer`.

*(I titoli presenti nell'array `_playlistTitles` sono semplici stringhe di testo usate a scopo dimostrativo; possono essere personalizzati liberamente nell'Inspector o nello script.)*

---

## Requisiti e installazione

1. **Clona la repository:**
   ```bash
   git clone [https://github.com/](https://github.com/)[TUO_USERNAME]/[NOME_REPO].git
   ```
2. **Apri il progetto in Unity Hub:**
   - Controlla la versione esatta di Unity in `ProjectSettings/ProjectVersion.txt` e aprilo con la stessa versione (o una LTS compatibile).
   - Al primo avvio Unity rigenererà automaticamente la cartella `Library/`.
3. **Importa DOTween (se escluso dal commit):**
   - Scarica e importa **DOTween (HOTween v2)** da Unity Asset Store / Package Manager (`Demigiant`).
   - Esegui **`Tools → Demigiant → DOTween Utility Panel → Setup DOTween...`** per completare la configurazione dei moduli (incluso supporto UI/TextMeshPro).
4. **Avvia la demo:**
   - Apri la scena principale in `Assets/Scenes/` e premi **Play**.
   - *(Opzionale)* Assegna file audio CC0/royalty-free all'array `_audioClips` del Prefab `MediaPlayer` e immagini di copertina/mappa personalizzate.

---

## Come aggiungere una nuova app

Grazie al disaccoppiamento offerto da `IBroadcaster` e `BaseFeature`, integrare un'ottava funzionalità navigabile (es. *Climatizzatore*) non richiede di modificare la logica degli altri 7 moduli:

1. Genera la struttura base (`*Feature` e `*Behaviour`) tramite il **Feature Generator** integrato nell'Editor di Unity.
2. Aggiungi la nuova voce all'enum **`AppType`**.
3. Istanzia e registra la nuova Feature dentro **`Client.InitFeatures()`** (oppure alla fine, come `SideBarFeature`, se si tratta di un pannello persistente).
4. Iscrivi la Feature agli eventi necessari su **`IBroadcaster`** (es. `ChangeAppEvent`) e collega il relativo pulsante nel dock del `Menu`.

---

## Controlli di debug e file legacy

- **`Client.Update()`:** ospita due stub di test via tastiera (protetti da `if (Keyboard.current == null) return;` per la sicurezza in VR):
  - **`W`**: incrementa/decrementa `_simulatedSpeed` pubblicando `SpeedUpdateEvent`.
  - **`T`**: pubblica `NetworkErrorEvent`.
- **File storici conservati per tracciabilità architetturale:** `NetworkErrorEvent.cs` (`Core/`), `MockEngine.cs` e `VehicleDataSimulator.cs` (`Mock/`) documentano le iterazioni preliminari poi sostituite da `ConnectivityChangeEvent` e `StartMockEngine()`.
- **Nota Console su `Navigation`:** al primo avvio può comparire un warning innocuo in `CreateLiveNavigationHUD()` dovuto all'aggiunta di `TextMeshProUGUI` su un oggetto che già contiene `Image`; lo script gestisce automaticamente il fallback creando il figlio `"StatusText"`.

---

## Limiti attuali e roadmap

- **Doppio scaling del volume:** `Settings` aggiorna attualmente sia `AudioListener.volume` sia `_audioSource.volume` tramite `VolumeChangeEvent` — da centralizzare su un unico livello.
- **Gestione ciclo di vita `StartMockEngine()`:** è un `async void` privo di `CancellationToken` esplicito e di controllo `activeInHierarchy`.
- **Uniformazione riferimenti e servizi:** estendere `_client.MainCanvas` anche agli altri 5 moduli (attualmente sicuri solo perché istanziati prima di `BrightnessOverlay`), registrare `SideBarFeature` in `Client.Features` e astrarre `ConnectivityService` dietro `IConnectivityService` dentro `Client.Services`.
- **Rifiniture UI e codice:** aggiungere `Remove<T>()` in `ManagedOnDestroy()`, salvare la `Sequence` di `ToastBehaviour` (`_seq?.Kill()`), sostituire i magic numbers (`55f`/`60f`), aggiungere `DOKill()`, ripristino in `OnDisable()` e persistenza in `ReorderableAppButton`, salvare `PlayerPrefs` solo al rilascio dello slider, spostare la sottoscrizione `OnAppRequested +=` dentro il controllo `if (behaviour != null)` in `MenuFeature.cs`, separare gli eventi oggi definiti dentro `SideBarFeature.cs` e valutare payload `struct` / cache dei delegati per ridurre allocazioni.
- **Estensioni VR e backend:** integrazione **XR Interaction Toolkit** sfruttando `Client.Controllers`, sostituzione dei mock con API REST/WebSocket reali e adozione di una macchina a stati finiti (FSM) per connettività degradata, riconnessione, timeout e nuove modalità di guida.

---

## Licenza

Il codice sorgente originale del progetto è distribuito con licenza **MIT** — vedi il file [LICENSE](LICENSE) per i dettagli.  
Le librerie di terze parti (es. **DOTween** di Demigiant, **TextMeshPro**) e gli eventuali asset esterni restano soggetti alle rispettive licenze dei proprietari.