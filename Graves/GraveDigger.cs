using System.Collections.Generic;
using ArcGravestones.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.GameRules;
using ConsolesForever.Minigames;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;

namespace ArcGravestones.Graves;

internal static class GraveDigger
{
    private static readonly List<DisplacedGrave> s_displaced = new();

    internal static void Bury(ServerPlayer player)
    {
        if (player.Level is not ServerLevel level || MinecraftApp.Instance.InMiniGame(MiniGameId.Any, true) ||
            !GraveRules.Enabled(level) || GraveSite.For(level, player) is not { } site)
            return;
        List<GraveItem> items = DeathItems.Take(player);
        if (items.Count == 0)
            return;
        GraveBlockEntity grave = Dig(level, site, player.GetDirection().GetOpposite());
        grave.Fill(GraveOwner.Of(player), items, TakeExperience(level, player));
        GraveNotes.Remember(player, site);
    }

    internal static void Displace(ServerLevel level, BlockPos pos, Direction facing, GraveBlockEntity grave)
    {
        s_displaced.Add(new DisplacedGrave(level, pos, facing, grave));
    }

    internal static void RestoreDisplaced()
    {
        for (int i = 0; i < s_displaced.Count; i++)
        {
            DisplacedGrave lost = s_displaced[i];
            BlockPos site = GraveSite.Near(lost.Level, lost.Pos) ?? lost.Pos;
            lost.Grave.MoveInto(Dig(lost.Level, site, lost.Facing));
        }

        s_displaced.Clear();
    }

    private static GraveBlockEntity Dig(ServerLevel level, BlockPos site, Direction facing)
    {
        BlockState replaced = level.GetBlockState(site);
        level.SetBlock(site, GraveBlock.For(GraveSite.GroundUnder(level, site)).Towards(facing), 3, true);
        var grave = (GraveBlockEntity)level.GetBlockEntity(site);
        grave.Replaced = replaced;
        return grave;
    }

    private static int TakeExperience(ServerLevel level, ServerPlayer player)
    {
        if (!GraveRules.KeepExperience(level) || !level.GetGameRules().GetBoolean((int)GameRulesRule.Domobloot))
            return 0;
        int experience = player.GetExperienceReward(null);
        player.ExperienceLevel = 0;
        player.ExperienceProgress = 0.0f;
        return experience;
    }
}
