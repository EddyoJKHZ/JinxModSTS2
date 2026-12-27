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
        ["JinxStrike"] = "Peach (@PeachesPlace / peachesplace)",
        ["JinxBigBoom"] = "Sha xy",
        ["JinxBlastRadius"] = "Moza\nInstagram: @mizfitmoza\nX: @Mozaku1",
        ["JinxBothBarrels"] = "MANGO\nInstagram: @mgosketchess\nX & Tumblr: @mgosketches",
        ["JinxChainZap"] = "Jose Libril\nDeviantArt: joselibsu",
        ["JinxCheapShot"] = "I cannot find this artist, if you know their name, please leave a comment on the mod page :)",
        ["JinxDefend"] = "Envar Studio\nArtStation:\npedrokruger\ndawnatelloo\neissa\nhugolam\nrenanboe\nilse",
        ["JinxDirtyFighting"] = "Luu\nPixiv: Luu (ID: 2829868)\nArtStation: miluer",
        ["JinxDoubleDown"] = "Morgane Lau (Diceshimi)",
        ["JinxDuckAndCover"] = "Fortiche Production\nInstagram & X: @forticheprod",
        ["JinxGetExcited"] = "League of Legends: Wild Rift",
        ["JinxGunJuggler"] = "I cannot find this artist, if you know their name, please leave a comment on the mod page :)",
        ["JinxHailOfBullets"] = "Marcos Kenji Uchima (Mkuchima)\nInstagram: @mkuchima\nX: @marcosuchima\nArtStation: mkuchima",
        ["JinxHeavyBarrel"] = "PENPEN GAO\nInstagram: @penpen_gao\nArtStation: penpengao",
        ["JinxHotBarrel"] = "Fortiche Production\nInstagram & X: @forticheprod\nDoodles Unknown",
        ["JinxHotSwap"] = "Jamil SC (@jamilsc11)",
        ["JinxLooseCannon"] = "Fortiche Production\nInstagram & X: @forticheprod",
        ["JinxLooseRounds"] = "HM (signed 'HM 2021', original source not confirmed)",
        ["JinxMaximumChaos"] = "peachesinspring",
        ["JinxMiniRocket"] = "Fortiche Production\nInstagram & X: @forticheprod",
        ["JinxMisfire"] = "I cannot find this artist, if you know their name, please leave a comment on the mod page :)",
        ["JinxOvercharge"] = "Huy Thái (@alextsai13)",
        ["JinxOverdrive"] = "YuMu (宇暮)\nX: @yumuamoca",
        ["JinxOverheat"] = "KaiJu (@mochidayo_)",
        ["JinxPocketRockets"] = "Vaffer (vaffer08)",
        ["JinxQuickDraw"] = "Byz Sheep (@buzsheep)",
        ["JinxRecoilBoost"] = "@nnnnnnn05295992",
        ["JinxReload"] = "Fortiche Production\nInstagram & X: @forticheprod",
        ["JinxRevEngine"] = "Carrie (@carrieeart)",
        ["JinxRevUp"] = "Cas Vincent (@Cass_a_rollie / cass-a-rollie)",
        ["JinxRicochet"] = "Bits (@bitsbytits)",
        ["JinxRocketFactory"] = "League of Legends",
        ["JinxRocketJump"] = "League of Legends: Wild Rift\nLion Song",
        ["JinxRocketStash"] = "Legends of Runeterra\nYuyu Wong",
        ["JinxScatterShot"] = "I cannot find this artist, if you know their name, please leave a comment on the mod page :)",
        ["JinxShellGame"] = "Armel Munyaneza\nInstagram: @polluxery_ (and @polluxery)\nX: @Polluxery",
        ["JinxSpareParts"] = "Fortiche Production\nInstagram & X: @forticheprod",
        ["JinxStaticField"] = "I cannot find this artist, if you know their name, please leave a comment on the mod page :)",
        ["JinxSuperMegaDeathRocket"] = "Legends of Runeterra\nMonika Pałosz (@monikapalosz)",
        ["JinxSwapRoulette"] = "Fortiche Production\nInstagram & X: @forticheprod",
        ["JinxSwitcheroo"] = "Tom",
        ["JinxWeaponCheck"] = "Rachel Ho (@rachelhofs)",
        ["JinxWindUp"] = "Sua Balac (@s.balac)",
        ["JinxZap"] = "League of Legends: Wild Rift",
        ["FishbonesPower"] = "Tom",
        ["GetExcitedPower"] = "Gab Ramllo (@gabramlloart)",
        ["GunJugglerPower"] = "Nami-Oki",
        ["HotBarrelPower"] = "Gab Ramllo (@gabramlloart)",
        ["LooseCannonPower"] = "Nami-Oki",
        ["MaximumChaosPower"] = "Nami-Oki",
        ["OverdrivePower"] = "Gab Ramllo (@gabramlloart)",
        ["PowPowPower"] = "Tom",
        ["RecoilBoostPower"] = "Nami-Oki",
        ["RicochetPower"] = "Nami-Oki",
        ["RocketFactoryPower"] = "Gab Ramllo (@gabramlloart)",
        ["RocketStashPower"] = "Gab Ramllo (@gabramlloart)",
        ["SwapRoulettePower"] = "Gab Ramllo (@gabramlloart)",
        ["WindUpPower"] = "Nami-Oki",
        ["DuctTape"] = "DCgreenhaven",
        ["DynamiteBundle"] = "Ivan Dubovik (@vandubovik)",
        ["FlameChompers"] = "Benjamin Thomas (Benjam2910 / u/Pvt_LovelyJubbley)",
        ["JinxBandage"] = "Freepik",
        ["JinxScope"] = "Andi Nur Abdillah (andinur)",
        ["ScrapMagnet"] = "Magnet illustration by CSA-Archive / Getty Images",
        ["TrustyGuns"] = "Tom"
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