using System;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using BepInEx.Logging;
using HarmonyLib;
using SUSModder.Integration.ModSupport;
using SUSModder.Integration.Patches;

namespace SUSModder.Integration
{
    /// <summary>
    /// Główny plugin BepInEx 6 (Bleeding Edge) dla SUSModder Integration.
    /// 
    /// Funkcje:
    /// 1. Wykrywa który mod jest załadowany (TOU-Mira lub Syzyf)
    /// 2. Instaluje Harmony patche do wykrywania kodów lobby
    /// 3. Zapisuje kod lobby do %APPDATA%/SUSModder/lobby-bridge.json
    ///    → odczytywane przez SUSModder.Core/LobbyBridgeFileReader (FileSystemWatcher)
    /// 
    /// Detekcja: nasłuchuje IL2CPPChainloader.Instance.Finished,
    /// aby sprawdzić registry PO załadowaniu wszystkich pluginów.
    /// 
    /// Instalacja:
    /// - Skopiuj SUSModder.Integration.dll do BepInEx/plugins/
    /// - Wymaga BepInEx 6 (Unity IL2CPP, Bleeding Edge)
    /// - Wymaga Town of Us: Mira LUB TownOfUs-Syzyf
    /// </summary>
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInProcess("Among Us.exe")]
    [BepInDependency("auavengers.tou.mira", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("com.syzyf.townofus", BepInDependency.DependencyFlags.SoftDependency)]
    public class SUSModderIntegrationPlugin : BasePlugin
    {
        /// <summary>
        /// Unikalny identyfikator pluginu.
        /// </summary>
        public const string PluginGuid = "app.susmodder.integration";

        /// <summary>
        /// Nazwa pluginu.
        /// </summary>
        public const string PluginName = "SUSModder Integration";

        /// <summary>
        /// Wersja pluginu.
        /// </summary>
        public const string PluginVersion = "1.0.0";

        /// <summary>
        /// Instancja Harmony do patchowania.
        /// </summary>
        private Harmony? _harmony;

        /// <summary>
        /// Aktywna integracja moda (TOU-Mira lub Syzyf).
        /// </summary>
        private IModIntegration? _activeIntegration;

        /// <summary>
        /// Logger BepInEx.
        /// </summary>
        public new static ManualLogSource? Log;

        /// <summary>
        /// Inicjalizacja pluginu — wywoływana przez BepInEx przy starcie gry.
        /// Subskrybuje Finished event, który odpali się PO załadowaniu wszystkich pluginów.
        /// </summary>
        public override void Load()
        {
            Log = base.Log;
            Log.LogInfo($"=== {PluginName} v{PluginVersion} ===");
            Log.LogInfo($"Bridge path: {Bridge.LobbyBridgeWriter.GetBridgeFilePath()}");

            try
            {
                // Subskrybuj Finished event — chainloader odpali go po wszystkich pluginach
                IL2CPPChainloader.Instance.Finished += OnAllPluginsLoaded;
                Log.LogInfo("Waiting for all plugins to load before detecting mod...");
            }
            catch (Exception ex)
            {
                Log.LogError($"Failed to subscribe to chainloader: {ex}");
            }
        }

        /// <summary>
        /// Wywoływane po załadowaniu wszystkich pluginów przez chainloader.
        /// Tutaj wykonujemy detekcję moda i inicjalizację.
        /// </summary>
        private void OnAllPluginsLoaded()
        {
            try
            {
                // Krok 1: Wykryj załadowany mod
                var detectedMod = ModDetector.Detect();
                Log!.LogInfo($"Detected mod: {detectedMod}");

                // Krok 2: Utwórz integrację
                _activeIntegration = ModDetector.CreateIntegration(detectedMod);
                if (_activeIntegration == null)
                {
                    Log.LogWarning("No supported mod detected. Plugin will be inactive.");
                    Log.LogWarning("Supported mods: Town of Us: Mira (TOU-Mira), Town of Us: Syzyf");
                    return;
                }

                Log.LogInfo($"Active integration: {_activeIntegration.ModName}");

                // Krok 3: Zainicjalizuj integrację (cache refleksji)
                _activeIntegration.Initialize();

                // Krok 4: Zainstaluj Harmony patche
                _harmony = new Harmony(PluginGuid);
                GameStartManagerPatch.Apply(_activeIntegration, _harmony);
                AmongUsClientPatch.Apply(_activeIntegration, _harmony);
                LobbyBehaviourPatch.Apply(_activeIntegration, _harmony);

                Log.LogInfo("Harmony patches applied successfully.");
                Log.LogInfo("Plugin ready — lobby codes will be published to bridge file.");
            }
            catch (Exception ex)
            {
                Log!.LogError($"Failed to initialize plugin: {ex}");
            }
        }

        /// <summary>
        /// Cleanup przy wyłączaniu pluginu.
        /// </summary>
        /// <returns>true jeśli plugin może być bezpiecznie wyłączony.</returns>
        public override bool Unload()
        {
            Log?.LogInfo("Unloading SUSModder Integration...");

            _harmony?.UnpatchSelf();
            _harmony = null;
            _activeIntegration = null;

            return base.Unload();
        }
    }
}
