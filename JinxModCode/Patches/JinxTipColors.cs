using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using MegaCrit.Sts2.Core.Runs;
using JinxCharacter = JinxMod.JinxModCode.Character.JinxMod;

namespace JinxMod.JinxModCode.Patches;

// While you are playing Jinx: every tooltip box is pink, and the Artist box is light blue.
[HarmonyPatch(typeof(NHoverTipSet), "Init")]
public static class JinxTipColorPatch
{
    private static readonly Color ArtistColor = Color.FromHtml("6FCBF2");  // light blue
    private static readonly Color TipColor    = Color.FromHtml("FF6FB5");  // pink

    [HarmonyPostfix]
    public static void Postfix(NHoverTipSet __instance)
    {
        var state = RunManager.Instance.DebugOnlyGetState();
        if (state == null) return;
        var me = LocalContext.GetMe(state);
        if (me?.Character is not JinxCharacter) return;

        var container = Traverse.Create(__instance).Field("_textHoverTipContainer").GetValue<Control>();
        if (container == null) return;

        string artistTitle = LocString.Exists("static_hover_tips", "JINXMOD-ARTIST.title")
            ? new LocString("static_hover_tips", "JINXMOD-ARTIST.title").GetFormattedText()
            : "Artist";

        foreach (var child in container.GetChildren())
        {
            if (child is not Control tip) continue;
            var bg = tip.GetNodeOrNull<CanvasItem>("%Bg");
            if (bg == null) continue;

            var title = tip.GetNodeOrNull<Control>("%Title");
            bool isArtist = title != null && title.Visible && title.Get("text").AsString() == artistTitle;
            bg.Modulate = isArtist ? ArtistColor : TipColor;
        }
    }
}