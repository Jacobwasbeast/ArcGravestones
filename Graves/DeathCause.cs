using System.Globalization;
using ConsolesForever.Core;
using ConsolesForever.Nbt;
using ConsolesForever.Network.Packets.Clientbound;
using ConsolesForever.Server.Players;
using ConsolesForever.Util.Text;

namespace ArcGravestones.Graves;

internal sealed class DeathCause
{
    private const string KindTag = "Kind";
    private const string KillerTag = "Killer";
    private const string KillerNameTag = "KillerName";
    private const string Text = "gui.arcgravestones.cause.";
    private string _kind = "died";
    private long _killer;
    private string _killerName = "";

    internal static DeathCause Of(ServerPlayer player)
    {
        ClientboundChatPacket message = player.GetCombatTracker().GetDeathMessagePacket();
        return new DeathCause
        {
            _kind = KindOf(message.Message),
            _killer = message.Ints.Count > 0 ? message.Ints[0] : 0,
            _killerName = message.Strings.Count > 1 ? message.Strings[1] : ""
        };
    }

    internal static DeathCause Load(CompoundTag tag)
    {
        return new DeathCause
        {
            _kind = tag.GetString(KindTag),
            _killer = tag.GetLong(KillerTag),
            _killerName = tag.GetString(KillerNameTag)
        };
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutString(KindTag, _kind);
        tag.PutLong(KillerTag, _killer);
        tag.PutString(KillerNameTag, _killerName);
        return tag;
    }

    internal string Describe()
    {
        string killer = _killerName.Length > 0 || _killer == 0
            ? _killerName
            : MinecraftApp.Instance.GetEntityName((ulong)_killer, -1);
        return killer.Length == 0
            ? L10N.GetString(Text + _kind)
            : string.Format(CultureInfo.InvariantCulture, L10N.GetString(Text + _kind + "_by"), killer);
    }

    private static string KindOf(ChatPacketMessage message)
    {
        switch (message)
        {
            case ChatPacketMessage.DeathInFire:
            case ChatPacketMessage.DeathInFireFighting:
            case ChatPacketMessage.DeathOnFire:
            case ChatPacketMessage.DeathOnFireFighting:
            case ChatPacketMessage.DeathHotFloor:
            case ChatPacketMessage.DeathHotFloorEscaping:
                return "burned";
            case ChatPacketMessage.DeathLightningBolt:
            case ChatPacketMessage.DeathLightningBoltAlternate:
                return "lightning";
            case ChatPacketMessage.DeathLava:
            case ChatPacketMessage.DeathLavaEscaping:
                return "lava";
            case ChatPacketMessage.DeathInWall:
            case ChatPacketMessage.DeathCramming:
                return "suffocated";
            case ChatPacketMessage.DeathDrown:
            case ChatPacketMessage.DeathDrownEscaping:
                return "drowned";
            case ChatPacketMessage.DeathStarve:
                return "starved";
            case ChatPacketMessage.DeathCactus:
            case ChatPacketMessage.DeathCactusEscaping:
            case ChatPacketMessage.DeathSweetBerryBush:
            case ChatPacketMessage.DeathSweetBerryBushEscaping:
                return "pricked";
            case ChatPacketMessage.DeathFall:
            case ChatPacketMessage.DeathFellLadder:
            case ChatPacketMessage.DeathFellVines:
            case ChatPacketMessage.DeathFellWater:
            case ChatPacketMessage.DeathFellHigh:
            case ChatPacketMessage.DeathFellDoomed:
            case ChatPacketMessage.DeathFellDoomedBy:
            case ChatPacketMessage.DeathFellDoomedByItem:
            case ChatPacketMessage.DeathFellFinished:
            case ChatPacketMessage.DeathFellFinishedItem:
                return "fell";
            case ChatPacketMessage.DeathFlyIntoWall:
                return "crashed";
            case ChatPacketMessage.DeathOutOfWorld:
                return "void";
            case ChatPacketMessage.DeathExplosion:
            case ChatPacketMessage.DeathExplosionAlternate:
            case ChatPacketMessage.DeathExplosionBy:
            case ChatPacketMessage.DeathBadRespawnPoint:
                return "blown_up";
            case ChatPacketMessage.DeathMagic:
            case ChatPacketMessage.DeathIndirectMagic:
            case ChatPacketMessage.DeathIndirectMagicItem:
            case ChatPacketMessage.DeathDragonBreath:
                return "magic";
            case ChatPacketMessage.DeathWither:
                return "withered";
            case ChatPacketMessage.DeathAnvil:
            case ChatPacketMessage.DeathFallingBlock:
                return "squashed";
            case ChatPacketMessage.DeathArrow:
            case ChatPacketMessage.DeathArrowItem:
                return "shot";
            default:
                return "died";
        }
    }
}
