using SUSModder.Integration.Bridge;
using SUSModder.Integration.Models;

namespace SUSModder.Integration.ModSupport
{
    /// <summary>
    /// Helper do publikacji kodu lobby przez bridge file.
    /// Używany przez Harmony patche do zapisu danych.
    /// </summary>
    public static class BridgePublisher
    {
        /// <summary>
        /// Publikuje kod lobby do pliku bridge.
        /// </summary>
        /// <param name="code">Kod lobby (np. "ABCDEF").</param>
        /// <param name="modType">Typ moda.</param>
        /// <param name="region">Region gry.</param>
        /// <param name="maxPlayers">Maksymalna liczba graczy.</param>
        /// <param name="isPublic">Czy lobby jest publiczne.</param>
        public static void PublishLobbyCode(
            string code,
            DetectedModType modType,
            string region,
            int maxPlayers,
            bool isPublic)
        {
            var data = new LobbyBridgeData
            {
                Code = code,
                ModId = (int)modType,
                Region = region,
                MaxPlayers = maxPlayers,
                IsPublic = isPublic
            };

            LobbyBridgeWriter.Write(data);
        }
    }
}
