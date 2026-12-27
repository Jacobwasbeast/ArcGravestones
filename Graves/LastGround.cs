using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server;
using ConsolesForever.Server.Players;
using ConsolesForever.Util.Math;

namespace ArcGravestones.Graves;

internal static class LastGround
{
    private static readonly Dictionary<PlayerUID, Footing> s_footings = new();

    internal static void Follow(MinecraftServer server)
    {
        List<ServerPlayer> players = server.Players.Players;
        for (int i = 0; i < players.Count; i++)
        {
            ServerPlayer player = players[i];
            if (!player.OnGround || player.Y < 0.0 || player.IsSpectator())
                continue;
            PlayerUID id = PlayerIds.Of(player);
            if (!s_footings.TryGetValue(id, out Footing footing))
            {
                footing = new Footing();
                s_footings.Add(id, footing);
            }

            footing.Dimension = player.Dimension;
            footing.X = Mth.Floor(player.X);
            footing.Y = Mth.Floor(player.Y);
            footing.Z = Mth.Floor(player.Z);
        }
    }

    internal static BlockPos? Of(ServerPlayer player)
    {
        return s_footings.TryGetValue(PlayerIds.Of(player), out Footing footing) &&
               footing.Dimension == player.Dimension
            ? new BlockPos(footing.X, footing.Y, footing.Z)
            : null;
    }

    internal static void Clear() => s_footings.Clear();
}
