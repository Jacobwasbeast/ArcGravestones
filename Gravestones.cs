using System.Collections.Generic;
using Arc;
using Arc.Api.BlockEntities;
using Arc.Api.Entity.Event;
using Arc.Api.Event.Lifecycle;
using Arc.Api.Event.Player;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using ArcGravestones.Blocks;
using ArcGravestones.Graves;
using ConsolesForever.Blocks;
using ConsolesForever.Server.Players;

namespace ArcGravestones;

public sealed class Gravestones : IModInitializer
{
    internal const string Id = "arcgravestones";
    private const float Hardness = 1.5f;
    private const float BlastProof = 3600000.0f;

    internal static BlockEntityType<GraveBlockEntity> EntityType { get; private set; }
    internal static List<GraveBlock> Stones { get; } = new();

    public void OnInitialize()
    {
        GraveRules.Register();
        var builder = ArcBlockEntityTypeBuilder.Create(() => new GraveBlockEntity());
        AddStone("stone", false);
        AddStone("mossy", false);
        AddStone("sandstone", false);
        AddStone("blackstone", true);
        AddStone("end_stone", false);
        EntityType = Registry.Register(Registry.BlockEntityTypes, Id + ":grave", builder.Build());
        PlayerBlockBreakEvents.Before.Register((world, player, pos, state, blockEntity) =>
        {
            if (blockEntity is not GraveBlockEntity grave)
                return true;
            grave.Open((ServerPlayer)player);
            return false;
        });
        ServerTickEvents.EndServerTick.Register(server =>
        {
            LastGround.Follow(server);
            GraveDigger.RestoreDisplaced();
        });
        ServerPlayerEvents.BeforeInventoryDrop.Register(GraveDigger.Bury);
        ServerPlayerEvents.AfterRespawn.Register((oldPlayer, newPlayer, alive) => GraveNotes.TellPlace(newPlayer));
        ServerLifecycleEvents.ServerStopping.Register(server =>
        {
            LastGround.Clear();
            GraveNotes.Clear();
        });

        void AddStone(string name, bool lightText)
        {
            var stone = Registry.Register(Registry.Blocks, Id + ":" + name + "_grave",
                ArcBlockSettings.Of(Material.Stone).Strength(Hardness, BlastProof).NonOpaque()
                    .Apply(new GraveBlock(name, lightText)));
            builder.AddBlock(stone);
            Stones.Add(stone);
        }
    }
}
