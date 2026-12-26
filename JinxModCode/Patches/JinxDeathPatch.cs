using System;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace JinxMod.JinxModCode.Patches;

public static class JinxDeath
{
    public const string SlideTex = "res://JinxMod/images/combat/jinx_death_slide.png";
    public const string FlatTex = "res://JinxMod/images/combat/jinx_death_flat.png";
    public const float SlideDistance = 140f;
    public const float SlideTime = 0.75f;

    public static Sprite2D? GetSprite(NCreature c)
    {
        if (c.Visuals?.GetNodeOrNull<AnimationPlayer>("AnimationPlayer") == null) return null;
        return c.Visuals.GetNodeOrNull<Sprite2D>("Visuals/Sprite");
    }

    public static void Show(Sprite2D sprite, string path, float s)
    {
        var tex = GD.Load<Texture2D>(path);
        sprite.Texture = tex;
        sprite.Offset = new Vector2(0f, -tex.GetHeight() / 2f);
        sprite.Scale = new Vector2(s, s);
        sprite.Rotation = 0f;
    }
}

[HarmonyPatch(typeof(NCreature), nameof(NCreature.StartDeathAnim))]
public static class JinxDeathAnimPatch
{
    [HarmonyPostfix]
    public static void Postfix(NCreature __instance, ref float __result)
    {
        var sprite = JinxDeath.GetSprite(__instance);
        if (sprite == null) return;

        __instance.Visuals.GetNode<AnimationPlayer>("AnimationPlayer").Stop();
        sprite.SetMeta("jinx_flip", sprite.FlipH);
        sprite.FlipH = false;
        float s = sprite.Scale.Y;
        JinxDeath.Show(sprite, JinxDeath.SlideTex, s);

        var tween = __instance.CreateTween();
        tween.TweenProperty(sprite, "position:x", -JinxDeath.SlideDistance, JinxDeath.SlideTime)
            .SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        tween.TweenCallback(Callable.From(() => JinxDeath.Show(sprite, JinxDeath.FlatTex, s)));

        __result = Math.Max(__result, JinxDeath.SlideTime + 0.4f);
    }
}

[HarmonyPatch(typeof(NCreature), nameof(NCreature.StartReviveAnim))]
public static class JinxReviveAnimPatch
{
    [HarmonyPostfix]
    public static void Postfix(NCreature __instance)
    {
        var sprite = JinxDeath.GetSprite(__instance);
        if (sprite == null) return;

        sprite.Position = new Vector2(0f, 0f);
        sprite.Modulate = Colors.White;
        if (sprite.HasMeta("jinx_flip")) sprite.FlipH = (bool)sprite.GetMeta("jinx_flip");
        JinxWeaponLook.Apply(__instance);
        __instance.Visuals.GetNode<AnimationPlayer>("AnimationPlayer").Play("idle");
    }
}
