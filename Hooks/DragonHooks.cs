using Arc;
using ArcGravestones.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs.Bosses;
using ConsolesForever.Levels;

namespace ArcGravestones.Hooks;

[Mixin(typeof(EnderDragon))]
public static class DragonHooks
{
    [WrapCall("CheckWalls", "Level::RemoveBlock")]
    public static bool Spare(Level level, ref BlockPos pos, ref bool result)
    {
        return level.GetBlockState(pos).GetBlock() is not GraveBlock;
    }
}
