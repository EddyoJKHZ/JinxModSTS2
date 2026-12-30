using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Combat;
using JinxCharacter = JinxMod.JinxModCode.Character.JinxMod;

namespace JinxMod.JinxModCode.Patches;

// Helper for Jinx's cut-out animation clips (idle etc.), plus the slide-and-lie-down death.
public static class JinxAnim
{
    public static bool IsJinx(NCreature node) => node.Entity?.Player?.Character is JinxCharacter;

    public static AnimatedSprite2D? Get(NCreature node) =>
        node.Visuals?.GetNodeOrNull<AnimatedSprite2D>("%Visuals/Anim");

    public static float Length(AnimatedSprite2D a, string clip) =>
        a.SpriteFrames.HasAnimation(clip)
            ? a.SpriteFrames.GetFrameCount(clip) / (float)a.SpriteFrames.GetAnimationSpeed(clip)
            : 0f;

    public static void Play(NCreature node, string clip)
    {
        var a = Get(node);
        if (a == null || !a.SpriteFrames.HasAnimation(clip)) return;
        a.Play(clip);
    }

    // Back to the standing loop. Does nothing while a clip is still playing, or if she is lying dead.
    public static void Idle(NCreature node)
    {
        var a = Get(node);
        if (a == null || !a.Visible || a.IsPlaying()) return;
        a.Play("idle");
    }

    // Play a one-shot clip from its first frame; when it ends she goes back to idle.
    public static AnimatedSprite2D? Start(NCreature node, string clip)
    {
        var a = Get(node);
        if (a == null || !a.Visible || !a.SpriteFrames.HasAnimation(clip)) return null;
        if (!a.HasMeta("jinx_hook"))
        {
            a.SetMeta("jinx_hook", true);
            a.AnimationFinished += () =>
            {
                if (GodotObject.IsInstanceValid(a) && a.Visible && a.Animation != "idle") a.Play("idle");
            };
        }
        a.Play(clip);
        a.Frame = 0;
        return a;
    }

    // Flinch when hit (only if she is just standing around).
    public static void Hit(NCreature node)
    {
        var a = Get(node);
        if (a == null || !a.Visible) return;
        if (a.Animation == "idle" && a.IsPlaying()) Start(node, "block");
    }
}

public static class JinxDeath
{
    private const string SlideTex = "res://JinxMod/images/combat/jinx_death_slide.png";
    private const string FlatTex  = "res://JinxMod/images/combat/jinx_death_flat.png";
    public const float SlideDistance = 140f;
    public const float SlideTime     = 0.75f;

    public static void Start(NCreature node)
    {
        var anim   = JinxAnim.Get(node);
        var sprite = node.Visuals?.GetNodeOrNull<Sprite2D>("%Visuals/Sprite");
        if (sprite == null) return;

        if (node.Visuals?.FindChild("AnimationPlayer", true, false) is AnimationPlayer ap) ap.Stop();
        if (anim != null) { anim.Stop(); anim.Visible = false; }

        var slide = GD.Load<Texture2D>(SlideTex);
        var flat  = GD.Load<Texture2D>(FlatTex);
        sprite.Visible  = true;
        sprite.FlipH    = false;
        sprite.Rotation = 0f;
        sprite.Position = Vector2.Zero;
        sprite.Modulate = Colors.White;
        sprite.Texture  = slide;
        sprite.Offset   = new Vector2(0, -slide.GetHeight() / 2f);

        var t = sprite.CreateTween();
        t.TweenProperty(sprite, "position:x", -SlideDistance, SlideTime)
         .SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        t.TweenCallback(Callable.From(() =>
        {
            if (!GodotObject.IsInstanceValid(sprite)) return;
            sprite.Texture = flat;
            sprite.Offset  = new Vector2(0, -flat.GetHeight() / 2f);
        }));
    }

    public static void Reset(NCreature node)
    {
        var anim   = JinxAnim.Get(node);
        var sprite = node.Visuals?.GetNodeOrNull<Sprite2D>("%Visuals/Sprite");
        if (sprite != null)
        {
            sprite.Visible  = false;
            sprite.Position = Vector2.Zero;
            sprite.Modulate = Colors.White;
            sprite.FlipH    = false;
        }
        if (anim != null) { anim.Visible = true; anim.Play("idle"); }
    }
}

[HarmonyPatch(typeof(NCreature), "StartDeathAnim")]
public static class JinxDeathAnimPatch
{
    public static void Postfix(NCreature __instance, ref float __result)
    {
        if (!JinxAnim.IsJinx(__instance)) return;
        JinxDeath.Start(__instance);
        __result = Mathf.Max(__result, JinxDeath.SlideTime + 0.4f);
    }
}

[HarmonyPatch(typeof(NCreature), "StartReviveAnim")]
public static class JinxReviveAnimPatch
{
    public static void Postfix(NCreature __instance)
    {
        if (!JinxAnim.IsJinx(__instance)) return;
        JinxDeath.Reset(__instance);
    }
}
