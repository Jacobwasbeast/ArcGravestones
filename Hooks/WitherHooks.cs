using Arc;
using ArcGravestones.Blocks;
using ConsolesForever.Blocks;
using ConsolesForever.Entities.Mobs.Bosses;

namespace ArcGravestones.Hooks;

[Mixin(typeof(WitherBoss))]
public static class WitherHooks
{
    [Inject("CanDestroy", At.Head)]
    public static void Spare(Block block, ref CallbackInfo ci, ref bool result)
    {
        if (block is not GraveBlock)
            return;
        result = false;
        ci.Cancel();
    }
}
