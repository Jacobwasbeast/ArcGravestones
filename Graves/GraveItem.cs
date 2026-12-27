using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcGravestones.Graves;

internal sealed class GraveItem(string section, int slot, ItemInstance stack)
{
    internal const string OwnInventory = "";
    internal const int Loose = -1;
    private const string SectionTag = "Section";
    private const string SlotTag = "Slot";
    private const string StackTag = "Stack";

    internal string Section { get; } = section;
    internal int Slot { get; } = slot;
    internal ItemInstance Stack { get; } = stack;

    internal static GraveItem Load(CompoundTag tag)
    {
        return new GraveItem(tag.GetString(SectionTag), tag.GetInt(SlotTag),
            new ItemInstance(tag.GetCompound(StackTag)));
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutString(SectionTag, Section);
        tag.PutInt(SlotTag, Slot);
        tag.Put(StackTag, Stack.Save(new CompoundTag()));
        return tag;
    }
}
