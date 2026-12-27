using System.Globalization;
using Arc;
using Arc.Api.Client.Hints;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Rendering;
using ArcGravestones.Blocks;
using ArcGravestones.Graves;
using ArcGravestones.Rendering;
using ConsolesForever.Client;
using ConsolesForever.Core;
using ConsolesForever.Util.Text;

namespace ArcGravestones;

public sealed class GravestonesClient : IClientModInitializer
{
    private const string Text = "gui.arcgravestones.";
    private const int Nether = -1;
    private const int End = 1;

    public void OnInitializeClient()
    {
        GraveOptions.Register();
        BlockEntityRendererRegistry.Instance.Register(Gravestones.EntityType, dispatcher => new GraveRenderer());
        ButtonPromptCallback.Event.Register(Offer);
        ClientPlayNetworking.RegisterGlobalReceiver(GraveNotes.PlaceChannel, (client, handler, buffer, sender) =>
        {
            if (!GraveOptions.TellPlace.Get(handler.PlayerId))
                return;
            string place = buffer.ReadVarInt() switch
            {
                Nether => "place_nether",
                End => "place_end",
                _ => "place"
            };
            Show(client, handler.PlayerId, string.Format(CultureInfo.InvariantCulture, L10N.GetString(Text + place),
                buffer.ReadVarInt(), buffer.ReadVarInt(), buffer.ReadVarInt()));
        });
        ClientPlayNetworking.RegisterGlobalReceiver(GraveNotes.FullChannel, (client, handler, buffer, sender) =>
            Show(client, handler.PlayerId, L10N.GetString(Text + "full")));
        ClientPlayNetworking.RegisterGlobalReceiver(GraveNotes.RefusedChannel, (client, handler, buffer, sender) =>
            Show(client, handler.PlayerId, string.Format(CultureInfo.InvariantCulture,
                L10N.GetString(Text + "refused"), buffer.ReadString())));
        ClientPlayNetworking.RegisterGlobalReceiver(GraveRules.OpenChannel,
            (client, handler, buffer, sender) => GraveRules.ReceiveOpenToAll(buffer.ReadBoolean()));
    }

    private static void Show(Minecraft client, int pad, string text)
    {
        client.Gui.AddMessage(text, pad, false, false, false, false);
    }

    private static void Offer(ButtonPrompts prompts)
    {
        HitResult hit = Minecraft.GetInstance().HitResult;
        if (prompts.GetTargetBlock()?.GetBlock() is not GraveBlock ||
            prompts.GetPlayer().Level.GetBlockEntity(hit.AsBlockPos) is not GraveBlockEntity grave)
            return;
        if (grave.MayOpen(prompts.GetPlayer()))
        {
            prompts.SetUse(Text + "take");
            return;
        }

        prompts.ClearUse();
        prompts.ClearAttack();
    }
}
