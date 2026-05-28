using System;
using System.IO;
using SUSModder.Integration.Models;

namespace SUSModder.Integration.Bridge
{
    /// <summary>
    /// Zapisuje dane lobby do pliku %APPDATA%/SUSModder/lobby-bridge.json.
    /// Używany przez SUSModder.Core/LobbyBridgeFileReader do automatycznego
    /// wykrywania kodów lobby.
    /// 
    /// JSON budowany ręcznie — bez zależności od System.Text.Json,
    /// który nie jest dostępny w runtime BepInEx 6 BE (.NET 6.0 ma v6, nie v8).
    /// 
    /// Plik jest atomowy — najpierw zapis do temp, potem rename.
    /// FileSystemWatcher w SUSModder odbiera zdarzenie zmiany.
    /// </summary>
    public static class LobbyBridgeWriter
    {
        private static readonly string BridgeFilePath;

        static LobbyBridgeWriter()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var bridgeDir = Path.Combine(appData, "SUSModder");

            if (!Directory.Exists(bridgeDir))
            {
                Directory.CreateDirectory(bridgeDir);
            }

            BridgeFilePath = Path.Combine(bridgeDir, "lobby-bridge.json");
        }

        /// <summary>
        /// Zapisuje dane lobby do pliku bridge.
        /// Atomic write: temp file → rename.
        /// </summary>
        /// <param name="data">Dane lobby do zapisania.</param>
        public static void Write(LobbyBridgeData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            data.Timestamp = DateTime.UtcNow.ToString("O");
            data.BridgeVersion = 1;

            var tempPath = BridgeFilePath + ".tmp";

            try
            {
                var json = BuildJson(data);
                File.WriteAllText(tempPath, json);
                if (File.Exists(BridgeFilePath))
                    File.Delete(BridgeFilePath);
                File.Move(tempPath, BridgeFilePath);
            }
            catch (Exception ex)
            {
                // W grze nie możemy logować do konsoli SUSModder,
                // więc logujemy do pliku BepInEx.
                try
                {
                    var logPath = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                        "SUSModder", "bridge-error.log");
                    File.AppendAllText(logPath,
                        $"[{DateTime.UtcNow:O}] LobbyBridgeWriter.Write() failed: {ex.Message}\n");
                }
                catch
                {
                    // Last resort — nie możemy nic zrobić
                }

                // Cleanup temp file
                try { File.Delete(tempPath); } catch { }
            }
        }

        /// <summary>
        /// Buduje JSON ręcznie — bez zależności od bibliotek zewnętrznych.
        /// </summary>
        private static string BuildJson(LobbyBridgeData data)
        {
            // Ręczne budowanie JSON dla maksymalnej kompatybilności.
            // Format: {"code":"...","modId":...,"region":"...","maxPlayers":...,"isPublic":...,"timestamp":"...","bridgeVersion":1}
            return "{" +
                   "\"code\":\"" + EscapeJson(data.Code) + "\"," +
                   "\"modId\":" + data.ModId + "," +
                   "\"region\":\"" + EscapeJson(data.Region) + "\"," +
                   "\"maxPlayers\":" + data.MaxPlayers + "," +
                   "\"isPublic\":" + (data.IsPublic ? "true" : "false") + "," +
                   "\"timestamp\":\"" + EscapeJson(data.Timestamp) + "\"," +
                   "\"bridgeVersion\":" + data.BridgeVersion +
                   "}";
        }

        /// <summary>
        /// Escape'uje string do JSON (tylko znaki wymagające escapowania).
        /// </summary>
        private static string EscapeJson(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            return value
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\n", "\\n")
                .Replace("\r", "\\r")
                .Replace("\t", "\\t");
        }

        /// <summary>
        /// Sprawdza czy plik bridge istnieje.
        /// </summary>
        public static bool BridgeFileExists()
        {
            return File.Exists(BridgeFilePath);
        }

        /// <summary>
        /// Zwraca ścieżkę do pliku bridge (do diagnostyki).
        /// </summary>
        public static string GetBridgeFilePath()
        {
            return BridgeFilePath;
        }
    }
}
