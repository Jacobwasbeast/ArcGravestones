using System;
using System.Collections.Generic;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Server.Players;

namespace ArcGravestones.Graves;

internal static class GraveReturn
{
    internal static void Give(ServerPlayer player, List<GraveItem> items)
    {
        items.RemoveAll(item => PutInEmptyHome(player, item));
        items.RemoveAll(item => SwapIntoHome(player, item));
        items.RemoveAll(item => Fit(player.Inventory, item.Stack));
        player.Inventory.SetChanged();
    }

    private static bool PutInEmptyHome(ServerPlayer player, GraveItem item)
    {
        IContainer home = HomeOf(player, item);
        if (home == null || !home.GetItem((uint)item.Slot).IsEmpty())
            return false;
        home.SetItem((uint)item.Slot, item.Stack);
        return true;
    }

    private static bool SwapIntoHome(ServerPlayer player, GraveItem item)
    {
        IContainer home = HomeOf(player, item);
        if (home == null)
            return false;
        ItemInstance current = home.GetItem((uint)item.Slot);
        bool worn = home != player.Inventory || item.Slot >= Inventory.InventorySize;
        if (worn && EnchantmentHelper.HasBindingCurse(current))
            return false;
        home.SetItem((uint)item.Slot, item.Stack);
        if (Fit(player.Inventory, current))
            return true;
        home.SetItem((uint)item.Slot, current);
        return false;
    }

    private static IContainer HomeOf(ServerPlayer player, GraveItem item)
    {
        if (item.Slot < 0)
            return null;
        if (item.Section == GraveItem.OwnInventory)
            return player.Inventory;
        PlayerInventorySection section = player.Inventory.GetSection(item.Section);
        return section != null && item.Slot < section.Size && section.CreateSlot(item.Slot).MayPlace(item.Stack)
            ? section
            : null;
    }

    private static bool Fit(Inventory inventory, ItemInstance stack)
    {
        for (uint slot = 0; slot < Inventory.InventorySize && !stack.IsEmpty(); slot++)
        {
            ItemInstance held = inventory.GetItem(slot);
            if (!Stacks(held, stack))
                continue;
            int moved = Math.Min(stack.GetCount(), held.GetMaxStackSize() - held.GetCount());
            if (moved <= 0)
                continue;
            held.Grow(moved);
            stack.Shrink(moved);
        }

        if (stack.IsEmpty())
            return true;
        int free = inventory.GetFreeSlot();
        if (free < 0)
            return false;
        inventory.SetItem((uint)free, stack);
        return true;
    }

    private static bool Stacks(ItemInstance held, ItemInstance stack)
    {
        return !held.IsEmpty() && held.IsStackable() && ItemInstance.IsSame(held, stack) &&
               ItemInstance.TagMatches(held, stack);
    }
}
