using ArcGravestones.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Server.Levels;

namespace ArcGravestones.Graves;

internal sealed class DisplacedGrave
{
    internal DisplacedGrave(ServerLevel level, BlockPos pos, Direction facing, GraveBlockEntity grave)
    {
        Level = level;
        Pos = pos;
        Facing = facing;
        Grave = grave;
    }

    internal ServerLevel Level { get; }
    internal BlockPos Pos { get; }
    internal Direction Facing { get; }
    internal GraveBlockEntity Grave { get; }
}
