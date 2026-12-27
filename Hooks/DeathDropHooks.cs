using Arc;
using ArcGravestones.Graves;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Players;

namespace ArcGravestones.Hooks;

[Mixin(typeof(Inventory))]
public static class DeathDropHooks
{
    [Inject("DropAll", At.Head)]
    public static void Bury(Inventory self, ref CallbackInfo ci)
    {
        if (self.Player is ServerPlayer player && !player.IsAlive())
            GraveDigger.Bury(player);
    }
}
