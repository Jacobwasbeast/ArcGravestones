using System;
using System.Globalization;
using ArcGravestones.Graves;
using ConsolesForever.Client.Gui;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Util.Text;

namespace ArcGravestones.Rendering;

internal static class GraveLabel
{
    private const float StoneTop = 1.06f;
    private const float Scale = 0.02f;
    private const float FullSizeDistance = 3.5f;
    private const float SmallestSize = 0.3f;
    private const int Line = 10;
    private const int Edge = 3;
    private const int Top = -Line - Edge;
    private const int Bottom = Line + Edge - 2;
    private const float Shade = 0.45f;
    private const int NameColour = unchecked((int)0xFFFFFFFF);
    private const int CauseColour = unchecked((int)0xFFBBBBBB);

    internal static void Draw(BlockEntityRenderDispatcher dispatcher, GraveOwner owner, float x, float y, float z)
    {
        Font font = dispatcher.Font;
        string name = string.Format(CultureInfo.InvariantCulture, L10N.GetString("gui.arcgravestones.grave"),
            owner.Name);
        string cause = owner.Cause.Describe();
        int half = Math.Max(font.Width(name), font.Width(cause)) / 2 + Edge;
        float distance = MathF.Sqrt((x + 0.5f) * (x + 0.5f) + (z + 0.5f) * (z + 0.5f));
        float scale = Scale * Math.Clamp(distance / FullSizeDistance, SmallestSize, 1.0f);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + StoneTop + Bottom * scale, z + 0.5f);
        GlStateManager.Rotatef(-dispatcher.CameraYRot, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(dispatcher.CameraXRot, 1.0f, 0.0f, 0.0f);
        GlStateManager.Scalef(-scale, -scale, scale);
        GlStateManager.DisableLighting();
        GlStateManager.DepthMask(false);
        GlStateManager.DisableDepthTest();
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(4, 5);
        DrawPlate(half);
        font.Draw(name, -font.Width(name) / 2, -Line, NameColour);
        font.Draw(cause, -font.Width(cause) / 2, 0, CauseColour);
        GlStateManager.DisableBlend();
        GlStateManager.EnableDepthTest();
        GlStateManager.DepthMask(true);
        GlStateManager.EnableLighting();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.PopMatrix();
    }

    private static void DrawPlate(int half)
    {
        GlStateManager.DisableTexture();
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        builder.Begin();
        builder.SetColor(0.0f, 0.0f, 0.0f, Shade);
        builder.Vertex(-half, Top, 0.0f);
        builder.Vertex(-half, Bottom, 0.0f);
        builder.Vertex(half, Bottom, 0.0f);
        builder.Vertex(half, Top, 0.0f);
        builder.End();
        GlStateManager.EnableTexture();
    }
}
