using BepInEx.Unity.IL2CPP;
using SUSModder.Integration.Models;

namespace SUSModder.Integration.ModSupport
{
    /// <summary>
    /// Wykrywa który mod (TOU-Mira czy Syzyf) jest załadowany w procesie Among Us.
    /// 
    /// Strategia: sprawdza IL2CPPChainloader.Instance.Plugins po GUID pluginu.
    /// TOU-Mira GUID: auavengers.tou.mira
    /// Syzyf GUID:   com.syzyf.townofus
    /// </summary>
    public static class ModDetector
    {
        /// <summary>
        /// GUID pluginu TOU-Mira (z BepInAutoPlugin).
        /// </summary>
        private const string TouMiraGuid = "auavengers.tou.mira";

        /// <summary>
        /// GUID pluginu Syzyf (z BepInPlugin Id).
        /// </summary>
        private const string SyzyfGuid = "com.syzyf.townofus";

        /// <summary>
        /// Wykrywa załadowany mod przez sprawdzenie BepInEx plugin registry.
        /// </summary>
        /// <returns>Typ wykrytego moda lub Unknown.</returns>
        public static DetectedModType Detect()
        {
            try
            {
                var plugins = IL2CPPChainloader.Instance.Plugins;

                if (plugins.TryGetValue(TouMiraGuid, out _))
                {
                    return DetectedModType.TouMira;
                }

                if (plugins.TryGetValue(SyzyfGuid, out _))
                {
                    return DetectedModType.Syzyf;
                }
            }
            catch
            {
                // Fallback: jeśli Plugins nie jest dostępne, zwracamy Unknown
            }

            return DetectedModType.Unknown;
        }

        /// <summary>
        /// Tworzy odpowiednią integrację dla wykrytego moda.
        /// </summary>
        /// <param name="modType">Typ wykrytego moda.</param>
        /// <returns>Implementacja IModIntegration lub null jeśli Unknown.</returns>
        public static IModIntegration? CreateIntegration(DetectedModType modType)
        {
            return modType switch
            {
                DetectedModType.TouMira => new TouMiraIntegration(),
                DetectedModType.Syzyf => new SyzyfIntegration(),
                _ => null
            };
        }
    }
}
