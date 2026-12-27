using ConsolesForever.Entities.Players;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;

namespace ArcGravestones.Graves;

internal sealed class GraveOwner
{
    private const string IdTag = "Id";
    private const string NameTag = "Name";
    private const string SkinTag = "Skin";
    private const string TextureTag = "Texture";
    private const string CauseTag = "Cause";
    private PlayerUID _id;

    internal string Name { get; private init; } = "";
    internal string Skin { get; private init; } = "";
    internal int Texture { get; private init; }
    internal DeathCause Cause { get; private init; } = new();

    internal static GraveOwner Of(ServerPlayer player)
    {
        return new GraveOwner
        {
            _id = PlayerIds.Of(player),
            Name = player.GetDisplayName(),
            Skin = player.SkinLocation,
            Texture = player.GetTexture(),
            Cause = DeathCause.Of(player)
        };
    }

    internal bool Is(Player player) => _id != default && PlayerIds.Of(player) == _id;

    internal static GraveOwner Load(CompoundTag tag)
    {
        string id = tag.GetString(IdTag);
        return new GraveOwner
        {
            _id = id.Length == 0 ? default : new PlayerUID(id),
            Name = tag.GetString(NameTag),
            Skin = tag.GetString(SkinTag),
            Texture = tag.GetInt(TextureTag),
            Cause = DeathCause.Load(tag.GetCompound(CauseTag))
        };
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutString(IdTag, _id.ToString());
        tag.PutString(NameTag, Name);
        tag.PutString(SkinTag, Skin);
        tag.PutInt(TextureTag, Texture);
        tag.Put(CauseTag, Cause.Save());
        return tag;
    }
}
