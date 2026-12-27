using System;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcGravestones.Graves;

internal static class GraveSite
{
    private const int Reach = 8;
    private const int Lowest = 1;
    private const int Highest = 255;
    private const int GroundDepth = 16;

    internal static BlockPos? For(ServerLevel level, ServerPlayer player)
    {
        var place = new BlockPos(Mth.Floor(player.X), Mth.Floor(player.Y), Mth.Floor(player.Z));
        BlockPos? ground = LastGround.Of(player);
        if (place.Y < Lowest && ground.HasValue)
            return Near(level, ground.Value);
        return Near(level, place) ?? (ground.HasValue ? Near(level, ground.Value) : null);
    }

    internal static BlockPos? Near(ServerLevel level, BlockPos place)
    {
        var start = new BlockPos(place.X, Math.Clamp(place.Y, Lowest, Highest), place.Z);
        LoadAround(level, start);
        BlockPos? free = Nearest(level, start, IsFree);
        return free.HasValue ? Settle(level, free.Value) : Nearest(level, start, IsDiggable);
    }

    internal static Block GroundUnder(ServerLevel level, BlockPos site)
    {
        BlockPos pos = site;
        for (int depth = 0; depth < GroundDepth && pos.Y > 0; depth++)
        {
            pos = pos.Below();
            BlockState state = level.GetBlockState(pos);
            if (!state.GetMaterial().IsReplaceable())
                return state.GetBlock();
        }

        return GameBlocks.Air;
    }

    private static void LoadAround(ServerLevel level, BlockPos start)
    {
        var chunks = (ServerChunkCache)level.GetChunkSource();
        for (int x = (start.X - Reach) >> 4; x <= (start.X + Reach) >> 4; x++)
        {
            for (int z = (start.Z - Reach) >> 4; z <= (start.Z + Reach) >> 4; z++)
            {
                if (!level.Dimension.ContainsChunk(x, z) || chunks.HasChunk(x, z))
                    continue;
                chunks.Create(x, z);
                chunks.Drop(x, z);
            }
        }
    }

    private static BlockPos? Nearest(ServerLevel level, BlockPos start, Func<ServerLevel, BlockPos, bool> accepts)
    {
        for (int radius = 0; radius <= Reach; radius++)
        {
            BlockPos? best = null;
            int bestDistance = int.MaxValue;
            for (int x = -radius; x <= radius; x++)
            {
                for (int y = -radius; y <= radius; y++)
                {
                    bool edge = Math.Abs(x) == radius || Math.Abs(y) == radius;
                    for (int z = -radius; z <= radius; z += edge || radius == 0 ? 1 : radius * 2)
                    {
                        int distance = x * x + y * y + z * z;
                        if (distance >= bestDistance)
                            continue;
                        var pos = new BlockPos(start.X + x, start.Y + y, start.Z + z);
                        if (!IsInside(level, pos) || !accepts(level, pos))
                            continue;
                        best = pos;
                        bestDistance = distance;
                    }
                }
            }

            if (best.HasValue)
                return best;
        }

        return null;
    }

    private static BlockPos Settle(ServerLevel level, BlockPos free)
    {
        if (level.GetBlockState(free).GetMaterial().IsLiquid())
            return free;
        BlockPos pos = free;
        while (pos.Y > Lowest)
        {
            BlockPos below = pos.Below();
            if (!IsFree(level, below) || level.GetBlockState(below).GetMaterial().IsLiquid())
                return pos;
            pos = below;
        }

        return free;
    }

    private static bool IsInside(ServerLevel level, BlockPos pos)
    {
        return pos.Y >= Lowest && pos.Y <= Highest && level.WorldBorder.IsWithinBounds(pos) &&
               level.Dimension.ContainsChunk(pos.X >> 4, pos.Z >> 4) &&
               level.ChunkSource.HasChunk(pos.X >> 4, pos.Z >> 4);
    }

    private static bool IsFree(ServerLevel level, BlockPos pos)
    {
        return level.GetBlockState(pos).GetMaterial().IsReplaceable() && level.GetBlockEntity(pos) == null;
    }

    private static bool IsDiggable(ServerLevel level, BlockPos pos)
    {
        return level.GetBlockState(pos).GetDestroySpeed(level, pos) >= 0.0f && level.GetBlockEntity(pos) == null;
    }
}
