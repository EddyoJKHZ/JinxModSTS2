using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace JinxMod.JinxModCode.Patches;

public static class JinxArtists
{
    // Key = the class name of the card, relic or potion in your code.
    // Value = the artist name shown in the tooltip.
    public static readonly Dictionary<string, string> Credits = new()
    {
        // ["JinxZap"] = "ArtistName",
        // ["TrustyGuns"] = "ArtistName",
        ["JinxStrike"] = "Peach"
    };

    public static IHoverTip? TipFor(object model)
    {
        if (!Credits.TryGetValue(model.GetType().Name, out var artist)) return null;
        if (!LocString.Exists("static_hover_tips", "JINXMOD-ARTIST.title")) return null;
        return new HoverTip(new LocString("static_hover_tips", "JINXMOD-ARTIST.title"), artist);
    }
}

[HarmonyPatch(typeof(CardModel), nameof(CardModel.HoverTips), MethodType.Getter)]
public static class JinxCardArtistPatch
{
    [HarmonyPostfix]
    public static void Postfix(CardModel __instance, ref IEnumerable<IHoverTip> __result)
    {
        var tip = JinxArtists.TipFor(__instance);
        if (tip != null) __result = __result.Prepend(tip);
    }
}

[HarmonyPatch(typeof(RelicModel), nameof(RelicModel.HoverTips), MethodType.Getter)]
public static class JinxRelicArtistPatch
{
    [HarmonyPostfix]
    public static void Postfix(RelicModel __instance, ref IEnumerable<IHoverTip> __result)
    {
        var tip = JinxArtists.TipFor(__instance);
        if (tip != null) __result = __result.Prepend(tip);
    }
}

[HarmonyPatch(typeof(PotionModel), nameof(PotionModel.HoverTips), MethodType.Getter)]
public static class JinxPotionArtistPatch
{
    [HarmonyPostfix]
    public static void Postfix(PotionModel __instance, ref IEnumerable<IHoverTip> __result)
    {
        var tip = JinxArtists.TipFor(__instance);
        if (tip != null) __result = __result.Prepend(tip);
    }
}