# Plan: Etap 2 — Przycisk publikacji kodu w UI gry

**Data:** 2026-05-28
**Status:** 📋 Zaplanowany
**Priorytet:** P2

---

## Cel

Dodać przycisk w lobby Among Us, który pozwala hostowi **ręcznie opublikować kod lobby** do bridge file. Przycisk zastępuje/uzupełnia automatyczną publikację przy `LobbyBehaviour.Start()`.

## Dlaczego

- Automatyczna publikacja działa, ale host może chcieć **kontrolować moment** publikacji
- Przycisk daje **feedback wizualny** że kod został opublikowany
- Rozwiązuje problem prywatnych lobby — host sam decyduje kiedy udostępnić
- Integracja z UI Among Us = **lepsze UX**

## Zakres

### MVP
- Przycisk "Share Code" w panelu hosta w lobby (obok Make Public / Game Options)
- Po kliknięciu: publikuje kod do bridge file (identycznie jak automat)
- Zmiana tekstu przycisku na "Code Shared ✓" po publikacji
- Przycisk widoczny tylko dla hosta

### Rozszerzenia (V2)
- Tooltip z kodem lobby
- Przycisk "Copy Code" do schowka
- Animacja potwierdzenia

## Wyzwania techniczne

### 1. UI Injection
- Among Us używa Unity UI (Canvas + GameObject)
- Potrzebujemy wstrzyknąć własny `GameObject` z `Button` do istniejącego panelu
- **Opcja A**: `GameObject.Instantiate()` na istniejącym przycisku (np. `MakePublicButton`)
- **Opcja B**: Stworzyć własny prefab przez `Il2CppInterop`
- **Opcja C**: Użyć Reactor API (`Reactor.Utilities.UI`)

### 2. Referencje do typów Unity
- `UnityEngine.UI.Button`, `UnityEngine.GameObject`, `TMPro.TextMeshProUGUI`
- Potrzebujemy `UnityEngine.CoreModule` i `UnityEngine.UI` interop assembly
- Rozwiązanie: `AmongUs.GameLibs.Steam` (tak jak TOU-Mira) LUB refleksja

### 3. Reakcja na stan lobby
- Przycisk powinien być widoczny tylko gdy host jest w lobby
- Po rozpoczęciu gry — ukryć
- Po powrocie do lobby — pokazać ponownie

## Architektura

```
Plugin.Load()
  → ModDetector.Detect()
  → GameTypes.Initialize()
  → LobbyUIInjector.Inject()          // NOWE: wstrzykuje przycisk
  → Harmony patche

LobbyUIInjector
  ├─ CreateShareButton()              // tworzy GameObject z Button
  ├─ InjectIntoHostPanel()            // dodaje do panelu hosta
  └─ OnShareClicked()                 // handler kliknięcia
       → BridgePublisher.PublishLobbyCode()
```

## Pliki do utworzenia/zmiany

| Plik | Akcja |
|---|---|
| `LobbyUIInjector.cs` | **Nowy** — tworzy i wstrzykuje przycisk |
| `Plugin.cs` | Wywołanie `LobbyUIInjector.Inject()` |
| `csproj` | Opcjonalnie: `AmongUs.GameLibs.Steam` do referencji Unity |

## Decyzje do podjęcia

| # | Pytanie | Opcje |
|---|---|---|
| D1 | Refleksja vs `AmongUs.GameLibs.Steam`? | Refleksja = brak zależności, ale dużo boilerplate. GameLibs = czysto ale wymaga unhollowing (MSBuild issue) |
| D2 | Który przycisk klonować? | `MakePublicButton` lub `StartButton` z `GameStartManager` |
| D3 | Automatyczna publikacja + przycisk, czy tylko przycisk? | Obie opcje: auto przy `LobbyBehaviour.Start()` + przycisk do ręcznej kontroli |
| D4 | Czy użyć Reactor API? | TOU-Mira zależy od Reactor — możemy użyć `Reactor.Utilities.UI` do uproszczenia UI injection |

## Szacowany czas

- **Refleksja + ręczne UI**: 2-3h (więcej boilerplate, ale działa jak GameTypes)
- **GameLibs + Reactor**: 1-2h (czystsze, ale wymaga rozwiązania MSBuild issue)
