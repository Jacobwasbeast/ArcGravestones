using Arc;
using ArcGravestones.Graves;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcGravestones.Hooks;

[Mixin(typeof(Player))]
public static class MenuDropHooks
{
    [Inject("Drop(ItemInstance,bool,bool)", At.Head)]
    public static void Keep(Player self, ItemInstance item, bool randomThrow, bool retainOwnership,
        ref CallbackInfo ci, ref ItemEntity result)
    {
        if (!DeathItems.Catch(self, item))
            return;
        result = null;
        ci.Cancel();
    }
}
