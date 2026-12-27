using Arc.Api.GameRules;
using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Levels;
using ConsolesForever.Server;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;

namespace ArcGravestones.Graves;

internal static class GraveRules
{
    internal static readonly Identifier OpenChannel = new(Gravestones.Id, "open_to_all");
    private static bool s_toldOpenToAll;

    internal static GameRuleKey<bool> GravesEnabled { get; private set; }
    internal static GameRuleKey<bool> GravesKeepExperience { get; private set; }
    internal static GameRuleKey<bool> GravesOpenToAll { get; private set; }

    internal static void Register()
    {
        GravesEnabled = Add("gravesEnabled", GameRuleFactory.CreateBooleanRule(true));
        GravesKeepExperience = Add("gravesKeepExperience", GameRuleFactory.CreateBooleanRule(true));
        GravesOpenToAll = Add("gravesOpenToAll", GameRuleFactory.CreateBooleanRule(false, TellAll));
        C2SPlayChannelEvents.Register.Register((handler, sender, server, channels) =>
        {
            if (channels.Contains(OpenChannel))
                Tell(handler.Player, ModGameRules.Of(server).GetBoolean(GravesOpenToAll));
        });
    }

    internal static bool Enabled(ServerLevel level) => ModGameRules.Of(level.Server).GetBoolean(GravesEnabled);

    internal static bool KeepExperience(ServerLevel level)
    {
        return ModGameRules.Of(level.Server).GetBoolean(GravesKeepExperience);
    }

    internal static bool OpenToAll(Level level)
    {
        return level is ServerLevel server
            ? ModGameRules.Of(server.Server).GetBoolean(GravesOpenToAll)
            : s_toldOpenToAll;
    }

    internal static void ReceiveOpenToAll(bool open)
    {
        s_toldOpenToAll = open;
    }

    private static GameRuleKey<bool> Add(string name, GameRuleType<bool> type)
    {
        return GameRuleRegistry.Register(name, GameRuleCategory.Player, type);
    }

    private static void TellAll(MinecraftServer server, bool open)
    {
        foreach (ServerPlayer player in PlayerLookup.All(server))
            Tell(player, open);
    }

    private static void Tell(ServerPlayer player, bool open)
    {
        if (!ServerPlayNetworking.CanSend(player, OpenChannel))
            return;
        PacketByteBuf buffer = PacketByteBufs.Create();
        buffer.WriteBoolean(open);
        ServerPlayNetworking.Send(player, OpenChannel, buffer);
    }
}
