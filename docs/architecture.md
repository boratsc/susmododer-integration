# SUSModder.Integration — Architektura

## Przegląd

`SUSModder.Integration.dll` to plugin BepInEx 5 (Unity IL2CPP) wstrzykiwany do procesu Among Us. Automatycznie wykrywa kod lobby gdy gracz jest hostem i zapisuje go do pliku bridge, który jest odczytywany przez aplikację SUSModder.

## Przepływ danych

```
Among Us (proces gry)                    SUSModder (aplikacja desktopowa)
┌─────────────────────────┐              ┌──────────────────────────────┐
│ SUSModder.Integration   │              │ SUSModder.Core               │
│  ├─ ModDetector         │              │  ├─ LobbyBridgeFileReader    │
│  ├─ Harmony Patches     │    JSON      │  │   (FileSystemWatcher)      │
│  │  ├─ GameStartManager │──────────────▶│  │                           │
│  │  └─ AmongUsClient    │   %APPDATA%  │  ├─ LobbyBoardPanel          │
│  └─ LobbyBridgeWriter ──┼─ /SUSModder/ │  │   (auto-publikacja)       │
│                          │  lobby-bridge│  └─ susmodder.app API        │
│                          │  .json      │                              │
└─────────────────────────┘              └──────────────────────────────┘
```

## Komponenty

### 1. Plugin.cs — punkt wejścia BepInEx

- Klasa `SUSModderIntegrationPlugin` dziedziczy po `BasePlugin` (BepInEx.Unity.IL2CPP)
- Atrybut `[BepInPlugin]` rejestruje plugin w BepInEx
- `Load()`: wykrywa mod → tworzy integrację → instaluje Harmony patche
- `Unload()`: czyści Harmony patche

### 2. ModDetector — wykrywanie moda

Strategie wykrywania:
1. Sprawdza załadowane assembly (AppDomain.CurrentDomain.GetAssemblies())
2. Szuka znanych nazw assembly: "TownOfUs-Mira", "TownOfUs-Syzyf"
3. Fallback: szuka charakterystycznych typów (np. "TownOfUs.Mira.Main")

### 3. IModIntegration — interfejs integracji

Każdy wspierany mod implementuje:
- `IsModLoaded()` — czy mod jest załadowany
- `GetCurrentLobbyCode()` — pobiera kod lobby (przez refleksję na GameStartManager.GameId)
- `GetMaxPlayers()` — max graczy (GameOptionsManager)
- `GetRegion()` — region (ServerManager.CurrentRegion)
- `IsLobbyPublic()` — czy publiczne (GameStartManager.isPublic)
- `Initialize()` — cache refleksji

### 4. Harmony Patches

#### GameStartManagerPatch
- `AfterMakePublic()` — host kliknął "Make Public" → publikuje kod
- `AfterResetStartState()` — host wrócił do lobby po grze → publikuje ponownie (jeśli publiczne)

#### AmongUsClientPatch
- `AfterPlayerJoined()` — gracz dołączył → aktualizuje bridge
- `AfterPlayerLeft()` — gracz wyszedł → aktualizuje bridge

### 5. LobbyBridgeWriter

- Zapisuje `LobbyBridgeData` jako JSON do `%APPDATA%/SUSModder/lobby-bridge.json`
- Atomic write: temp file → rename (FileSystemWatcher widzi pojedyncze zdarzenie)
- Error handling: loguje błędy do `bridge-error.log`

### 6. GameCodeConverter

- `IntToGameName(int)` → konwertuje GameId na kod lobby (string, 4-6 znaków A-Z)
- `GameNameToInt(string)` → konwersja odwrotna
- Algorytm z lookup_lobby.py (Among Us używa własnego alfabetu 26 liter)

## Format pliku bridge

```json
{
  "code": "ABCDEF",
  "modId": 13,
  "region": "Modded EU",
  "maxPlayers": 15,
  "isPublic": true,
  "timestamp": "2026-05-27T14:17:00.000Z",
  "bridgeVersion": 1
}
```

- `code` — kod lobby (4-6 znaków A-Z)
- `modId` — 13 = TOU-Mira, 7 = Syzyf
- `region` — "Modded EU", "Modded NA", "Modded Asia"
- `maxPlayers` — max liczba graczy
- `isPublic` — czy lobby publiczne
- `timestamp` — ISO 8601 UTC
- `bridgeVersion` — wersja protokołu (obecnie 1)

## Wymagania

- BepInEx 6 (Bleeding Edge, Unity IL2CPP) z Il2CppInterop
- Among Us (Steam lub Epic)
- Town of Us: Mira LUB TownOfUs-Syzyf
- .NET Standard 2.0

## Build

```bash
# Z Among Us w domyślnej ścieżce Steam:
dotnet build -p:AmongUsPath="C:\Program Files (x86)\Steam\steamapps\common\Among Us"

# Z lokalnymi assembly w ../libs/:
dotnet build
```

Wynik: `src/SUSModder.Integration/bin/Debug/netstandard2.0/SUSModder.Integration.dll`

## Instalacja

1. Skopiuj `SUSModder.Integration.dll` do `BepInEx/plugins/` w folderze Among Us
2. Uruchom Among Us z modem (TOU-Mira lub Syzyf)
3. Stwórz lobby i kliknij "Make Public" → kod pojawi się w SUSModder

## Zależności od zewnętrznych repozytoriów

| Repozytorium | URL | Rola |
|---|---|---|
| TOU-Mira | https://github.com/AU-Avengers/TOU-Mira.git | Mod referencyjny — typy, struktura |
| TownOfUs-Syzyf | https://github.com/LimeShep/TownOfUs-Syzyf.git | Mod referencyjny — typy, struktura |
| BetterCrewLink | https://github.com/OhMyGuus/BetterCrewLink.git | Potencjalna integracja w przyszłości |
