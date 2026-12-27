using System.Collections.Generic;
using Arc.Api.BlockEntities;
using ArcGravestones.Graves;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Entities.Players;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcGravestones.Blocks;

internal sealed class GraveBlockEntity : BlockEntity, IBlockEntityClientSerializable
{
    private const string OwnerTag = "Owner";
    private const string ItemsTag = "Items";
    private const string ExperienceTag = "Experience";
    private const string ReplacedTag = "Replaced";
    private readonly List<GraveItem> _items = new();
    private int _experience;

    internal GraveOwner Owner { get; private set; } = new();
    internal BlockState Replaced { get; set; } = GameBlocks.Air.DefaultBlockState;
    internal bool HasItems => _items.Count > 0;

    public override ulong GetType() => Gravestones.EntityType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new GraveBlockEntity();
        Clone(copy);
        copy.Load(Save(new CompoundTag()));
        return copy;
    }

    internal void Fill(GraveOwner owner, List<GraveItem> items, int experience)
    {
        Owner = owner;
        _items.AddRange(items);
        _experience = experience;
        SetChanged();
        this.Sync();
    }

    internal bool MayOpen(Player player)
    {
        if (player.IsSpectator() || !player.IsAlive())
            return false;
        return Owner.Is(player) || GraveRules.OpenToAll(Level);
    }

    internal void Open(ServerPlayer player)
    {
        if (!MayOpen(player))
        {
            if (player.IsAlive() && !player.IsSpectator())
                GraveNotes.TellRefused(player, Owner.Name);
            return;
        }

        GraveReturn.Give(player, _items);
        player.IncreaseXp(_experience);
        _experience = 0;
        SetChanged();
        Level.PlaySound(null, Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5, SoundEvents.ItemPickup, SoundSource.Players,
            0.5f, 1.0f, 0.0f);
        if (_items.Count > 0)
            GraveNotes.TellFull(player);
        else
            Level.SetBlock(Pos, Restored(), 3, true);
    }

    internal void MoveInto(GraveBlockEntity grave)
    {
        grave.Fill(Owner, _items, _experience);
        _items.Clear();
        _experience = 0;
    }

    private BlockState Restored()
    {
        Block block = Replaced.GetBlock();
        return block is DoublePlantBlock || !block.CanSurvive(Level, Pos, Replaced)
            ? GameBlocks.Air.DefaultBlockState
            : Replaced;
    }

    public void FromClientTag(CompoundTag tag)
    {
        Owner = GraveOwner.Load(tag.GetCompound(OwnerTag));
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        tag.Put(OwnerTag, Owner.Save());
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Owner = GraveOwner.Load(tag.GetCompound(OwnerTag));
        _experience = tag.GetInt(ExperienceTag);
        Replaced = NbtUtils.ReadBlockState(tag.GetCompound(ReplacedTag));
        _items.Clear();
        ListTag items = tag.GetList(ItemsTag, Tag.TagCompound);
        for (int i = 0; i < items.Size(); i++)
            _items.Add(GraveItem.Load(items.GetCompound(i)));
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.Put(OwnerTag, Owner.Save());
        tag.PutInt(ExperienceTag, _experience);
        tag.Put(ReplacedTag, NbtUtils.WriteBlockState(Replaced));
        var items = new ListTag();
        foreach (GraveItem item in _items)
            items.Add(item.Save());
        tag.Put(ItemsTag, items);
        return tag;
    }
}
