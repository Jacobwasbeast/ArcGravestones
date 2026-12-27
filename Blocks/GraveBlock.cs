using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcGravestones.Graves;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;

namespace ArcGravestones.Blocks;

internal sealed class GraveBlock : BaseEntityBlock
{
    private const double Pixel = 1.0 / 16.0;
    private const float DigTicks = 15.0f;
    private static readonly AABB s_outline = Box(0.5, 0.0, 0.5, 15.5, 14.5, 15.5);
    private static readonly AABB s_mound = Box(0.5, 0.0, 0.5, 15.5, 2.5, 15.5);

    private static readonly AABB[] s_stones =
    {
        Box(1.5, 0.0, 0.5, 14.5, 14.5, 5.0),
        Box(11.0, 0.0, 1.5, 15.5, 14.5, 14.5),
        Box(1.5, 0.0, 11.0, 14.5, 14.5, 15.5),
        Box(0.5, 0.0, 1.5, 5.0, 14.5, 14.5)
    };

    private readonly Tag<Block> _ground;

    internal GraveBlock(string name, bool lightText) : base(Material.Stone)
    {
        LightText = lightText;
        _ground = TagRegistry.Block(new Identifier(Gravestones.Id, name + "_ground"));
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North));
    }

    internal bool LightText { get; }
    private static DirectionProperty Facing => HorizontalDirectionalBlock.FacingProperty;

    internal static GraveBlock For(Block ground)
    {
        foreach (GraveBlock stone in Gravestones.Stones)
        {
            if (stone._ground.Contains(ground))
                return stone;
        }

        return Gravestones.Stones[0];
    }

    internal static Direction FacingOf(BlockState state) => state.GetValue(Facing);

    internal BlockState Towards(Direction facing) => DefaultBlockState.SetValue(Facing, facing);

    public override BlockEntity NewBlockEntity(Level level, int data) => Gravestones.EntityType.Instantiate();

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => BlockFaceShape.Undefined;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_outline;

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        AddCollisionAABB(pos, entityBox, collidingBoxes, s_mound);
        AddCollisionAABB(pos, entityBox, collidingBoxes, s_stones[state.GetValue(Facing).Data2D]);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(state.GetValue(Facing)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return Rotate(state, mirror.GetRotation(state.GetValue(Facing)));
    }

    public override BlockState GetBlockState(int data)
    {
        return DefaultBlockState.SetValue(Facing, Direction.From2DDataValue(data & 3));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Facing).Data2D;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { HorizontalDirectionalBlock.FacingProperty }, 1);
    }

    public override float GetDestroyProgress(BlockState state, Player player, Level level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) is GraveBlockEntity grave && grave.MayOpen(player) ? 1.0f / DigTicks : 0.0f;
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => true;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player is ServerPlayer server && level.GetBlockEntity(pos) is GraveBlockEntity grave)
            grave.Open(server);
        return true;
    }

    public override int GetResourceCount(ConsolesForever.Util.Math.Random random) => 0;

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (level is ServerLevel server && level.GetBlockEntity(pos) is GraveBlockEntity { HasItems: true } grave)
            GraveDigger.Displace(server, new BlockPos(pos.X, pos.Y, pos.Z), FacingOf(state), grave);
        base.OnRemove(level, pos, state);
    }

    private static AABB Box(double x0, double y0, double z0, double x1, double y1, double z1)
    {
        return AABB.NewPermanent(x0 * Pixel, y0 * Pixel, z0 * Pixel, x1 * Pixel, y1 * Pixel, z1 * Pixel);
    }
}
