using ConsolesForever.Entities.Players;

namespace ArcGravestones.Graves;

internal static class PlayerIds
{
    internal static PlayerUID Of(Player player) => player.Xuid == default ? player.OnlineXuid : player.Xuid;
}
