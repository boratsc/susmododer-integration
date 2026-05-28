using SUSModder.Integration.Models;

namespace SUSModder.Integration.ModSupport
{
    public sealed class SyzyfIntegration : IModIntegration
    {
        public DetectedModType ModType => DetectedModType.Syzyf;
        public string ModName => "Town of Us: Syzyf";

        public bool IsModLoaded() => true;
        public void Initialize() => GameTypes.Initialize();

        public string? GetCurrentLobbyCode()
        {
            return GameTypes.GetLobbyCode();
        }

        public int GetMaxPlayers() => GameTypes.GetMaxPlayers();
        public string GetRegion() => GameTypes.GetRegion();
        public bool IsLobbyPublic() => GameTypes.IsLobbyPublic();
    }
}
