using ArcGravestones.Blocks;
using ArcGravestones.Graves;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;

namespace ArcGravestones.Rendering;

internal sealed class GraveRenderer : BlockEntityRenderer
{
    private const float Pixel = 1.0f / 16.0f;
    private const float FaceBottom = 8.2f * Pixel;
    private const float FaceSize = 4.0f * Pixel;
    private const float FaceDepth = 0.5f - 11.4f * Pixel;
    private const float HatLift = 0.05f * Pixel;
    private const float SkinSize = 64.0f;
    private const float FaceStart = 8.0f;
    private const float HatOffset = 32.0f;
    private const float NameMiddle = 4.6f * Pixel;
    private const float NameDepth = 0.5f - 11.75f * Pixel;
    private const float NameWidth = 8.6f * Pixel;
    private const float NameScale = 0.22f * Pixel;
    private const int LetterMiddle = 4;
    private const int DarkText = unchecked((int)0xFF1A181C);
    private const int LightText = unchecked((int)0xFFD6CEDC);

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float partialTicks,
        int breakProgress, bool translucent, float alpha, bool useDisplayList)
    {
        if (breakProgress >= 0)
            return;
        var grave = (GraveBlockEntity)blockEntity;
        BlockState state = GetLevel().GetBlockState(grave.Pos);
        if (state.GetBlock() is not GraveBlock stone)
            return;
        int pad = Minecraft.GetInstance().Player.UserIndex;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f, (float)y, (float)z + 0.5f);
        GlStateManager.Rotatef(-90.0f * GraveBlock.FacingOf(state).Data2D, 0.0f, 1.0f, 0.0f);
        if (GraveOptions.ShowFaces.Get(pad))
            DrawFace(grave.Owner);
        DrawName(grave.Owner.Name, stone.LightText ? LightText : DarkText);
        GlStateManager.PopMatrix();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        if (!Minecraft.GetInstance().Options.HideGui && Dispatcher.CameraHitResult != null &&
            grave.Pos.Equals(Dispatcher.CameraHitResult.AsBlockPos) && GraveOptions.ShowLabels.Get(pad))
            GraveLabel.Draw(Dispatcher, grave.Owner, (float)x, (float)y, (float)z);
    }

    private void DrawFace(GraveOwner owner)
    {
        int skin = Dispatcher.Textures.LoadMemTexture(owner.Skin, owner.Texture);
        if (skin < 0)
            return;
        Dispatcher.Textures.Bind(skin);
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        builder.Begin();
        builder.SetNormal(0.0f, 0.0f, 1.0f);
        AddFace(builder, FaceStart, FaceDepth);
        AddFace(builder, FaceStart + HatOffset, FaceDepth + HatLift);
        builder.End();
    }

    private static void AddFace(BufferBuilder builder, float left, float depth)
    {
        const float Half = FaceSize * 0.5f;
        float u0 = left / SkinSize;
        float u1 = (left + FaceStart) / SkinSize;
        const float Top = FaceStart / SkinSize;
        const float Bottom = 2.0f * FaceStart / SkinSize;
        builder.VertexUV(-Half, FaceBottom, depth, u0, Bottom);
        builder.VertexUV(Half, FaceBottom, depth, u1, Bottom);
        builder.VertexUV(Half, FaceBottom + FaceSize, depth, u1, Top);
        builder.VertexUV(-Half, FaceBottom + FaceSize, depth, u0, Top);
    }

    private void DrawName(string name, int colour)
    {
        Font font = GetFont();
        int width = font.Width(name);
        if (width <= 0)
            return;
        float scale = System.Math.Min(NameScale, NameWidth / width);
        GlStateManager.Translatef(0.0f, NameMiddle, NameDepth);
        GlStateManager.Scalef(scale, -scale, scale);
        GlStateManager.DisableLighting();
        GlStateManager.DepthMask(false);
        font.Draw(name, -width / 2, -LetterMiddle, colour);
        GlStateManager.DepthMask(true);
        GlStateManager.EnableLighting();
    }
}
