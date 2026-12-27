using Arc.Api.Client.Options;
using Arc.Api.Util;
using ArcGravestones.Graves;

namespace ArcGravestones;

internal static class GraveOptions
{
    internal static ToggleOption ShowLabels { get; } = Add("show_labels");
    internal static ToggleOption TellPlace { get; } = Add("tell_place");
    internal static ToggleOption ShowFaces { get; } = Add("show_faces");

    internal static void Register()
    {
        ModOptions.Register(ShowLabels);
        ModOptions.Register(TellPlace);
        ModOptions.Register(ShowFaces);
        ModOptions.RegisterRule(Gravestones.Id, GraveRules.GravesEnabled);
        ModOptions.RegisterRule(Gravestones.Id, GraveRules.GravesKeepExperience);
        ModOptions.RegisterRule(Gravestones.Id, GraveRules.GravesOpenToAll);
    }

    private static ToggleOption Add(string name) => new(new Identifier(Gravestones.Id, name), true);
}
