using System;
using HarmonyLib;
using SUSModder.Integration.ModSupport;

namespace SUSModder.Integration.Patches
{
    /// <summary>
    /// Harmony patch na GameStartManager — wykrywa zmianę stanu lobby.
    /// 
    /// Hookowane metody:
    /// - MakePublic() — gdy host ustawia lobby jako publiczne → zapisuje kod do bridge
    /// - Start() — gdy gra się rozpoczyna → czyści bridge (opcjonalnie)
    /// 
    /// Kluczowe pola w GameStartManager (Assembly-CSharp, Among Us):
    /// - Instance (static) — singleton
    /// - GameId (int) — ID gry
    /// - isPublic (bool) — czy lobby publiczne
    /// - GameState — stan gry (NotStarted, Started, Ended)
    /// </summary>
    [HarmonyPatch]
    public static class GameStartManagerPatch
    {
        private static IModIntegration? _integration;
        private static bool _patchApplied;
        public static BepInEx.Logging.ManualLogSource? Log;

        public static void Apply(IModIntegration integration, Harmony harmony)
        {
            if (_patchApplied) return;
            _integration = integration;
            Log = SUSModderIntegrationPlugin.Log;
            Log?.LogInfo("GameStartManagerPatch: applying patches...");
            harmony.PatchAll(typeof(GameStartManagerPatch));
            Log?.LogInfo("GameStartManagerPatch: patches applied.");
            _patchApplied = true;
        }

        [HarmonyPostfix]
        [HarmonyPatch("GameStartManager", "MakePublic")]
        public static void AfterMakePublic()
        {
            Log?.LogInfo("GameStartManagerPatch: AfterMakePublic fired!");
            if (_integration == null) return;
            try
            {
                var code = _integration.GetCurrentLobbyCode();
                if (code == null) { Log?.LogWarning("GameStartManagerPatch: code is null"); return; }
                Log?.LogInfo($"GameStartManagerPatch: publishing code={code}");
                var maxPlayers = _integration.GetMaxPlayers();
                var region = _integration.GetRegion();
                BridgePublisher.PublishLobbyCode(code, _integration.ModType, region, maxPlayers, isPublic: true);
            }
            catch (Exception ex) { Log?.LogError($"GameStartManagerPatch: {ex}"); }
        }

        /// <summary>
        /// Hook na GameStartManager.Start() — lobby zostało wystartowane.
        /// Czyścimy bridge (gra już się toczy).
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch("GameStartManager", "Start")]
        public static void AfterStart()
        {
            // Opcjonalnie: wyczyść plik bridge gdy gra się rozpoczęła
            // Na razie zostawiamy — SUSModder ignoruje wpisy starsze niż 90s
        }
    }
}
