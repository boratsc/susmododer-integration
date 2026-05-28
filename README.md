# SUSModder.Integration

**BepInEx plugin do automatycznego wykrywania kodów lobby w Among Us z modem Town of Us (Mira/Syzyf).**

Część 3-etapowego systemu lobby SUSModder:
1. ✅ **Code Sharing + Chat** — zaimplementowane w SUSModder (frontend + backend)
2. 🚧 **DLL Bridge (ten projekt)** — automatyczne wykrywanie kodu z procesu gry
3. 🔮 **Lobby Searcher** — aktywne skanowanie serwerów Among Us (PoC w Python)

## Jak to działa

```
Among Us + TOU-Mira                SUSModder.exe
┌──────────────────┐              ┌──────────────────────┐
│ Plugin wykrywa   │   JSON file  │ FileSystemWatcher    │
│ MakePublic() ────┼──────────────▶ odczytuje kod ──────▶ Lobby Board API
│ Zapisuje kod do  │  lobby-bridge│ Auto-publikacja      │
│ bridge file      │  .json       │                      │
└──────────────────┘              └──────────────────────┘
```

1. Grasz jako host w Among Us z TOU-Mira lub Syzyf
2. Klikasz "Make Public" → plugin zapisuje kod do `%APPDATA%/SUSModder/lobby-bridge.json`
3. SUSModder automatycznie odczytuje kod (FileSystemWatcher)
4. Opcjonalnie auto-publikuje na Lobby Board (`/api/lobby-board`)

## Wspierane mody

| Mod | ModId | Repozytorium |
|-----|-------|-------------|
| Town of Us: Mira | 13 | https://github.com/AU-Avengers/TOU-Mira.git |
| Town of Us: Syzyf (Syzyfowy ToU) | 7 | https://github.com/LimeShep/TownOfUs-Syzyf.git |

## Struktura projektu

```
susmodder-integration/
├── SUSModder.Integration.sln
├── src/SUSModder.Integration/
│   ├── Plugin.cs                    # BepInEx entry point
│   ├── Models/
│   │   ├── LobbyBridgeData.cs       # Bridge JSON model
│   │   ├── ModType.cs               # Supported mod enum
│   │   └── GameCodeConverter.cs     # GameId ↔ lobby code
│   ├── Bridge/
│   │   └── LobbyBridgeWriter.cs     # Atomic JSON file writer
│   ├── Patches/
│   │   ├── GameStartManagerPatch.cs # Harmony: MakePublic, Start
│   │   └── AmongUsClientPatch.cs    # Harmony: PlayerJoined/Left
│   └── ModSupport/
│       ├── IModIntegration.cs       # Mod integration interface
│       ├── ModDetector.cs           # Auto-detect loaded mod
│       ├── TouMiraIntegration.cs    # TOU-Mira specific
│       ├── SyzyfIntegration.cs      # Syzyf specific
│       └── BridgePublisher.cs       # Integration → bridge writer
├── docs/
│   ├── architecture.md              # Architecture overview
│   ├── lobby-bridge-protocol.md     # Bridge file protocol spec
│   ├── plan-lobby-code-sharing-phase0.md
│   └── poc-lobby-code-sharing.md
└── libs/                            # Reference assemblies (gitignored)
```

## Build

### Wymagania
- .NET 6.0 SDK
- Among Us z BepInEx 6 (Bleeding Edge, Unity IL2CPP)
- Town of Us: Mira LUB TownOfUs-Syzyf

### Kompilacja

```bash
# Standardowy build (NuGet BepInEx 6 BE):
dotnet restore
dotnet build

# Build z referencjami do interop assembly (opcjonalnie):
dotnet build -p:AmongUsPath="C:\Program Files (x86)\Steam\steamapps\common\Among Us"
```

Wynikowy plik: `src/SUSModder.Integration/bin/Debug/net6.0/SUSModder.Integration.dll`

## Instalacja

1. Skopiuj `SUSModder.Integration.dll` do `BepInEx/plugins/` w folderze Among Us
2. Uruchom Among Us z modem
3. Plugin załaduje się automatycznie

## Dokumentacja

- [Architektura](docs/architecture.md)
- [Protokół Bridge](docs/lobby-bridge-protocol.md)
- [Plan implementacji](docs/plan-lobby-code-sharing-phase0.md)
- [POC Lobby Sharing](docs/poc-lobby-code-sharing.md)

## Zależne repozytoria

- [SUSModder](https://github.com/boratsc/SUSModder) — główna aplikacja
- [TOU-Mira](https://github.com/AU-Avengers/TOU-Mira.git) — mod referencyjny
- [TownOfUs-Syzyf](https://github.com/LimeShep/TownOfUs-Syzyf.git) — mod referencyjny
- [BetterCrewLink](https://github.com/OhMyGuus/BetterCrewLink.git) — przyszła integracja

## Licencja

Zgodna z licencją SUSModder.
