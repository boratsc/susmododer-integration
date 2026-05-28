using System;

namespace SUSModder.Integration.Models
{
    /// <summary>
    /// Dane zapisywane do pliku lobby-bridge.json przez DLL wstrzykniętą do Among Us.
    /// Odczytywane przez SUSModder.Core/LobbyBridgeFileReader (FileSystemWatcher).
    /// 
    /// Format zgodny z specyfikacją w DOC/POC/2026-05-27-lobby-code-sharing.md:
        /// { "code": "ABCDEF", "modId": 13, "region": "Modded EU", "maxPlayers": 15,
    ///   "isPublic": true, "timestamp": "2026-05-27T14:17:00.000Z", "bridgeVersion": 1 }
    /// </summary>
    public sealed class LobbyBridgeData
    {
        /// <summary>
        /// Kod lobby (4-6 znaków A-Z0-9).
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// ID moda z konfiguracji SUSModder.
        /// 13 = Town of Us: Mira (TOU-Mira), 7 = Syzyfowy ToU (Syzyf).
        /// </summary>
        public int ModId { get; set; }

        /// <summary>
        /// Region gry — "Modded EU", "Modded NA", "Modded Asia".
        /// </summary>
        public string Region { get; set; } = "Modded EU";

        /// <summary>
        /// Maksymalna liczba graczy w lobby.
        /// </summary>
        public int MaxPlayers { get; set; }

        /// <summary>
        /// Czy lobby jest publiczne.
        /// </summary>
        public bool IsPublic { get; set; }

        /// <summary>
        /// Timestamp zapisu (ISO 8601).
        /// </summary>
        public string Timestamp { get; set; } = DateTime.UtcNow.ToString("O");

        /// <summary>
        /// Wersja protokołu bridge (obecnie 1).
        /// </summary>
        public int BridgeVersion { get; set; } = 1;
    }
}
