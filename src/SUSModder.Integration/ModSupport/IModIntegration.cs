using SUSModder.Integration.Models;

namespace SUSModder.Integration.ModSupport
{
    /// <summary>
    /// Interfejs dla integracji z konkretnym modem Among Us.
    /// Każdy wspierany mod (TOU-Mira, Syzyf) implementuje ten interfejs.
    /// </summary>
    public interface IModIntegration
    {
        /// <summary>
        /// Typ moda, który ta integracja obsługuje.
        /// </summary>
        DetectedModType ModType { get; }

        /// <summary>
        /// Nazwa moda (do logów).
        /// </summary>
        string ModName { get; }

        /// <summary>
        /// Sprawdza czy dany mod jest załadowany w procesie gry.
        /// </summary>
        /// <returns>true jeśli mod jest aktywny.</returns>
        bool IsModLoaded();

        /// <summary>
        /// Pobiera kod lobby z bieżącego stanu gry.
        /// Zwraca null jeśli kod nie jest dostępny (np. gracz nie jest hostem).
        /// </summary>
        string? GetCurrentLobbyCode();

        /// <summary>
        /// Pobiera maksymalną liczbę graczy w lobby.
        /// </summary>
        int GetMaxPlayers();

        /// <summary>
        /// Pobiera bieżący region gry (serwer modowany).
        /// </summary>
        string GetRegion();

        /// <summary>
        /// Czy lobby jest publiczne.
        /// </summary>
        bool IsLobbyPublic();

        /// <summary>
        /// Inicjalizuje integrację (np. rejestruje Harmony patche specyficzne dla moda).
        /// Wywoływane po wykryciu moda.
        /// </summary>
        void Initialize();
    }
}
