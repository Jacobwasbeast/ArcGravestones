using System.Collections.Generic;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;
using ConsolesForever.Server.Players;

namespace ArcGravestones.Graves;

internal static class DeathItems
{
    private static Player s_closing;
    private static List<GraveItem> s_loose;

    internal static List<GraveItem> Take(ServerPlayer player)
    {
        var items = new List<GraveItem>();
        TakeFromMenu(player, items);
        TakeAll(player.Inventory, GraveItem.OwnInventory, items);
        PlayerInventorySection previous = null;
        foreach (Slot slot in player.InventoryMenu.Slots)
        {
            if (slot.Container is not PlayerInventorySection section || section == previous)
                continue;
            TakeAll(section, section.Key, items);
            previous = section;
        }

        return items;
    }

    internal static bool Catch(Player player, ItemInstance stack)
    {
        if (player != s_closing)
            return false;
        if (!stack.IsEmpty())
            s_loose.Add(new GraveItem(GraveItem.OwnInventory, GraveItem.Loose, stack));
        return true;
    }

    private static void TakeFromMenu(ServerPlayer player, List<GraveItem> items)
    {
        s_closing = player;
        s_loose = items;
        try
        {
            player.DoCloseContainer();
        }
        finally
        {
            s_closing = null;
            s_loose = null;
        }
    }

    private static void TakeAll(IContainer container, string section, List<GraveItem> items)
    {
        for (uint slot = 0; slot < container.GetContainerSize(); slot++)
        {
            ItemInstance stack = container.GetItem(slot);
            if (stack.IsEmpty())
                continue;
            container.SetItem(slot, ItemInstance.Empty);
            items.Add(new GraveItem(section, (int)slot, stack));
        }
    }
}
