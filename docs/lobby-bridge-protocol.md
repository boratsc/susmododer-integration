# Protokół Lobby Bridge

## Overview

Protokół komunikacji między `SUSModder.Integration.dll` (w procesie Among Us) a `SUSModder.exe` (aplikacja desktopowa) przez plik JSON.

## Plik bridge

- **Ścieżka:** `%APPDATA%/SUSModder/lobby-bridge.json`
- **Tryb zapisu:** Atomic (temp file → rename)
- **Tryb odczytu:** FileSystemWatcher (OS-level push, zero pollingu)
- **TTL:** 90 sekund (wpisy starsze są ignorowane przez SUSModder)

## Format (v1)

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

## Pola

| Pole | Typ | Opis |
|---|---|---|
| `code` | string | Kod lobby (4-6 znaków A-Z) |
| `modId` | int | ID moda w SUSModder (13=TOU-Mira, 7=Syzyf) |
| `region` | string | "Modded EU", "Modded NA", lub "Modded Asia" |
| `maxPlayers` | int | Maksymalna liczba graczy (z GameOptionsManager) |
| `isPublic` | bool | Czy lobby jest publiczne |
| `timestamp` | string | ISO 8601 UTC timestamp zapisu |
| `bridgeVersion` | int | Wersja protokołu (obecnie 1) |

## Flow

1. **Host tworzy lobby** → plugin czeka
2. **Host klika "Make Public"** → `GameStartManager.MakePublic()` → Harmony hook → `LobbyBridgeWriter.Write()`
3. **SUSModder (FileSystemWatcher)** → odczytuje plik → publikuje kod na lobby board (jeśli auto-publish włączone)
4. **TTL 90s** → SUSModder ignoruje starsze wpisy. Plugin nadpisuje plik przy każdej zmianie (player join/leave)

## Limitation & Edge Cases

- Plugin działa tylko gdy gracz jest **hostem** lobby
- Kod lobby jest dostępny tylko gdy `GameStartManager.GameId != 0`
- Prywatne lobby nie są publikowane (chyba że host zrobi "Make Public")
- Jeśli wiele instancji Among Us działa jednocześnie, tylko ostatnia nadpisuje plik
- Region jest pobierany z `ServerManager.CurrentRegion` — może być niedokładny dla modowanych serwerów
