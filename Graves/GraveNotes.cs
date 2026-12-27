using System.Collections.Generic;
using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Players;

namespace ArcGravestones.Graves;

internal static class GraveNotes
{
    internal static readonly Identifier PlaceChannel = new(Gravestones.Id, "place");
    internal static readonly Identifier FullChannel = new(Gravestones.Id, "full");
    internal static readonly Identifier RefusedChannel = new(Gravestones.Id, "refused");
    private static readonly Dictionary<PlayerUID, Footing> s_places = new();

    internal static void Remember(ServerPlayer player, BlockPos site)
    {
        s_places[PlayerIds.Of(player)] = new Footing
        {
            Dimension = player.Dimension, X = site.X, Y = site.Y, Z = site.Z
        };
    }

    internal static void TellPlace(ServerPlayer player)
    {
        if (!s_places.Remove(PlayerIds.Of(player), out Footing place) ||
            !ServerPlayNetworking.CanSend(player, PlaceChannel))
            return;
        PacketByteBuf buffer = PacketByteBufs.Create();
        buffer.WriteVarInt(place.Dimension);
        buffer.WriteVarInt(place.X);
        buffer.WriteVarInt(place.Y);
        buffer.WriteVarInt(place.Z);
        ServerPlayNetworking.Send(player, PlaceChannel, buffer);
    }

    internal static void TellFull(ServerPlayer player)
    {
        if (ServerPlayNetworking.CanSend(player, FullChannel))
            ServerPlayNetworking.Send(player, FullChannel, PacketByteBufs.Create());
    }

    internal static void TellRefused(ServerPlayer player, string owner)
    {
        if (!ServerPlayNetworking.CanSend(player, RefusedChannel))
            return;
        PacketByteBuf buffer = PacketByteBufs.Create();
        buffer.WriteString(owner);
        ServerPlayNetworking.Send(player, RefusedChannel, buffer);
    }

    internal static void Clear() => s_places.Clear();
}
