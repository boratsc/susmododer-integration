namespace SUSModder.Integration.Models
{
    /// <summary>
    /// Typy wspieranych modów przez SUSModder.Integration.
    /// </summary>
    public enum DetectedModType
    {
        /// <summary>Nie wykryto żadnego wspieranego moda.</summary>
        Unknown = 0,

        /// <summary>Town of Us: Mira (TOU-Mira) — modId = 13 w SUSModder.</summary>
        TouMira = 13,

        /// <summary>Town of Us: Syzyf — modId = 7 w SUSModder.</summary>
        Syzyf = 7
    }
}
