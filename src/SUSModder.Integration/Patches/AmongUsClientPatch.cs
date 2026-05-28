using HarmonyLib;
using SUSModder.Integration.ModSupport;

namespace SUSModder.Integration.Patches
{
    /// <summary>
    /// Harmony patch na AmongUsClient — wykrywa zdarzenia sieciowe gry.
    /// 
    /// Hookowane metody:
    /// - OnPlayerJoined(ClientData) — nowy gracz dołączył → aktualizacja bridge
    /// - OnPlayerLeft(ClientData, DisconnectReason) — gracz wyszedł → aktualizacja bridge
    /// - OnGameCreated(GameData) — host stworzył lobby (prywatne lub publiczne)
    /// 
    /// Kluczowe typy w Assembly-CSharp:
    /// - AmongUsClient.Instance — singleton
    /// - AmongUsClient.GameId — ID gry
    /// - AmongUsClient.GameMode — tryb gry
    /// </summary>
    [HarmonyPatch]
    public static class AmongUsClientPatch
    {
        private static IModIntegration? _integration;
        private static bool _patchApplied;

        /// <summary>
        /// Ustawia integrację i aplikuje patche.
        /// </summary>
        public static void Apply(IModIntegration integration, Harmony harmony)
        {
            if (_patchApplied)
                return;

            _integration = integration;
            harmony.PatchAll(typeof(AmongUsClientPatch));
            _patchApplied = true;
        }

        /// <summary>
        /// Hook na AmongUsClient.OnPlayerJoined().
        /// Aktualizuje lobby bridge gdy zmienia się liczba graczy.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch("AmongUsClient", "OnPlayerJoined")]
        public static void AfterPlayerJoined()
        {
            if (_integration == null)
                return;

            try
            {
                if (!_integration.IsLobbyPublic())
                    return;

                var code = _integration.GetCurrentLobbyCode();
                if (code == null)
                    return;

                var maxPlayers = _integration.GetMaxPlayers();
                var region = _integration.GetRegion();

                BridgePublisher.PublishLobbyCode(code, _integration.ModType, region, maxPlayers, isPublic: true);
            }
            catch
            {
                // Cicha obsługa błędów
            }
        }

        /// <summary>
        /// Hook na AmongUsClient.OnPlayerLeft().
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch("AmongUsClient", "OnPlayerLeft")]
        public static void AfterPlayerLeft()
        {
            if (_integration == null)
                return;

            try
            {
                if (!_integration.IsLobbyPublic())
                    return;

                var code = _integration.GetCurrentLobbyCode();
                if (code == null)
                    return;

                var maxPlayers = _integration.GetMaxPlayers();
                var region = _integration.GetRegion();

                BridgePublisher.PublishLobbyCode(code, _integration.ModType, region, maxPlayers, isPublic: true);
            }
            catch
            {
                // Cicha obsługa błędów
            }
        }
    }
}
