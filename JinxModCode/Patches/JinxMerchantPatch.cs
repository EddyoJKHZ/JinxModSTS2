using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;

namespace JinxMod.JinxModCode.Patches;

// The shop screen expects an animated Spine skeleton. Jinx's shop scene uses a plain AnimatedSprite2D
// instead, so for her we play our own loop and skip the game's Spine calls.
internal static class JinxMerchantHelper
{
    public static bool TryPlay(NMerchantCharacter c)
    {
        if (c.GetChildCount() == 0 || c.GetChild(0) is not AnimatedSprite2D a) return false;
        if (!a.SpriteFrames.HasAnimation("shop_idle")) return false;
        if (!a.IsPlaying()) a.Play("shop_idle");
        return true;
    }
}

[HarmonyPatch(typeof(NMerchantCharacter), nameof(NMerchantCharacter._Ready))]
public static class JinxMerchantReadyPatch
{
    public static bool Prefix(NMerchantCharacter __instance) => !JinxMerchantHelper.TryPlay(__instance);
}

[HarmonyPatch(typeof(NMerchantCharacter), nameof(NMerchantCharacter.PlayAnimation))]
public static class JinxMerchantPlayAnimationPatch
{
    public static bool Prefix(NMerchantCharacter __instance) => !JinxMerchantHelper.TryPlay(__instance);
}
