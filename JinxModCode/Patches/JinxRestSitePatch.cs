using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.RestSite;
using JinxCharacter = JinxMod.JinxModCode.Character.JinxMod;

namespace JinxMod.JinxModCode.Patches;

// Swaps Ironclad's campfire figure for the Jinx picture when the player is Jinx.
[HarmonyPatch(typeof(NRestSiteCharacter), nameof(NRestSiteCharacter._Ready))]
public static class JinxRestSitePatch
{
    private const float TargetHeight = 220f;   // how tall she is at the campfire
    private const float OffsetX = 0f;          // nudge left (-) or right (+)
    private const float OffsetY = 0f;          // nudge up (-) or down (+)

    public static void Postfix(NRestSiteCharacter __instance)
    {
        if (__instance.Player.Character is not JinxCharacter) return;

        Vector2 feet = Vector2.Zero;
        foreach (Node child in __instance.GetChildren())
        {
            if (child is Node2D n && n.GetClass() == "SpineSprite")
            {
                feet = n.Position;
                n.Visible = false;
            }
        }

        var tex = GD.Load<Texture2D>("res://JinxMod/images/combat/jinx_chibi.png");
        float s = TargetHeight / tex.GetHeight();
        var sprite = new Sprite2D
        {
            Texture = tex,
            Position = feet + new Vector2(OffsetX, OffsetY),
            Scale = new Vector2(s, s),
            Offset = new Vector2(0, -tex.GetHeight() / 2f),
        };
        __instance.AddChild(sprite);
        // Gentle breathing: scale pulses up and down, anchored at her feet
        var breath = sprite.CreateTween().SetLoops();
        Vector2 big = new Vector2(s * 1.015f, s * 1.03f);
        breath.TweenProperty(sprite, "scale", big, 2.2f)
            .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
        breath.TweenProperty(sprite, "scale", new Vector2(s, s), 2.2f)
            .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
    }
}