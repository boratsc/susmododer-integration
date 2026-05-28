using System;
using HarmonyLib;
using SUSModder.Integration.ModSupport;

namespace SUSModder.Integration.Patches
{
    [HarmonyPatch]
    public static class LobbyBehaviourPatch
    {
        private static IModIntegration? _integration;
        private static bool _patchApplied;
        private static bool _published;
        public static BepInEx.Logging.ManualLogSource? Log;

        public static void Apply(IModIntegration integration, Harmony harmony)
        {
            if (_patchApplied) return;
            _integration = integration;
            Log = SUSModderIntegrationPlugin.Log;
            Log?.LogInfo("LobbyBehaviourPatch: applying patches...");
            harmony.PatchAll(typeof(LobbyBehaviourPatch));
            Log?.LogInfo("LobbyBehaviourPatch: patches applied.");
            _patchApplied = true;
        }

        /// <summary>
        /// Hook na LobbyBehaviour.Start() — scena lobby załadowana.
        /// Sprawdza czy lobby jest publiczne i publikuje kod.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch("LobbyBehaviour", "Start")]
        public static void AfterLobbyStart()
        {
            Log?.LogInfo("LobbyBehaviourPatch: AfterLobbyStart fired!");
            if (_integration == null)
            {
                Log?.LogWarning("LobbyBehaviourPatch: _integration is null!");
                return;
            }
            try
            {
                TryPublish();
            }
            catch (Exception ex)
            {
                Log?.LogError($"LobbyBehaviourPatch: TryPublish failed: {ex}");
            }
        }

        /// <summary>
        /// Hook na GameStartManager.ResetStartState() — host wrócił do lobby.
        /// Resetuje flagę _published i próbuje ponownie.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch("GameStartManager", "ResetStartState")]
        public static void AfterResetStartState()
        {
            if (_integration == null) return;
            try
            {
                _published = false; // Reset — nowe lobby
                TryPublish();
            }
            catch { }
        }

        private static void TryPublish()
        {
            if (_published)
            {
                Log?.LogInfo("LobbyBehaviourPatch: already published, skipping.");
                return;
            }

            var code = _integration!.GetCurrentLobbyCode();
            if (code == null)
            {
                Log?.LogWarning("LobbyBehaviourPatch: GetCurrentLobbyCode returned null.");
                return;
            }

            Log?.LogInfo($"LobbyBehaviourPatch: publishing code={code}");

            var maxPlayers = _integration.GetMaxPlayers();
            var region = _integration.GetRegion();
            var isPublic = _integration.IsLobbyPublic();

            BridgePublisher.PublishLobbyCode(code, _integration.ModType, region, maxPlayers, isPublic);
            _published = true;
            Log?.LogInfo("LobbyBehaviourPatch: published successfully.");
        }
    }
}
