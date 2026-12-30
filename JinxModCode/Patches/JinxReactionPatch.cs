using System;
using Godot;
using HarmonyLib;
using JinxMod.JinxModCode.Powers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using JinxCharacter = JinxMod.JinxModCode.Character.JinxMod;
using MegaCrit.Sts2.Core.Commands;

namespace JinxMod.JinxModCode.Patches;

[HarmonyPatch(typeof(NCreature), nameof(NCreature.SetAnimationTrigger))]
public static class JinxReactionPatch
{
    private const float HopHeight    = 20f;   // skill: how high she hops
    private const float PowerUpScale = 1.08f; // power: how much she puffs up
    private const float ClipFps      = 20f;   // the animation clips play at 20 frames per second

    // One attack clip: which clip, which frame the shot happens on, where the gun tip is (measured from her feet).
    private sealed record Atk(string Clip, int Fire, Vector2 Muzzle, string Kind);

    private static readonly Atk PowPow    = new("powpow",    8, new Vector2(158f,  -95f), "pow");
    private static readonly Atk Fishbones = new("fishbones", 0, new Vector2(227f, -167f), "fish");
    private static readonly Atk Zapper1   = new("zapper1",   2, new Vector2(195f, -197f), "zap");
    private static readonly Atk Zapper2   = new("zapper2",   3, new Vector2(167f, -185f), "zap");
    private static bool _zapperAlt;

    public static Node2D? GetBody(NCreature c)
    {
        if (c.Entity?.Player?.Character is not JinxCharacter) return null;
        return c.Visuals?.GetNodeOrNull<Node2D>("%Visuals");
    }

    public static void KillOld(Node2D body)
    {
        if (!body.HasMeta("jinx_tween")) return;
        var old = body.GetMeta("jinx_tween").As<Tween>();
        if (old != null && GodotObject.IsInstanceValid(old)) old.Kill();
    }

    public static void Postfix(NCreature __instance, string trigger)
    {
        var body = GetBody(__instance);
        if (body == null) return;

        KillOld(body);
        body.Position = Vector2.Zero;
        body.Scale = Vector2.One;
        body.Rotation = 0f;
        body.Modulate = Colors.White;

        Tween t;
        switch (trigger)
        {
            case "Attack":
                AttackAnim(__instance, body);
                return;

            case "Hit":
                JinxAnim.Hit(__instance);
                t = body.CreateTween();
                t.TweenProperty(body, "modulate", new Color(1f, 0.45f, 0.45f), 0.06f);
                t.TweenProperty(body, "modulate", Colors.White, 0.25f);
                break;

            case "Cast":
                t = body.CreateTween();
                t.TweenProperty(body, "position:y", -HopHeight, 0.15f)
                 .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
                t.TweenProperty(body, "position:y", 0f, 0.20f)
                 .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.In);
                break;

            case "PowerUp":
                t = body.CreateTween();
                t.TweenProperty(body, "scale", new Vector2(PowerUpScale, PowerUpScale), 0.15f)
                 .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
                t.TweenProperty(body, "scale", Vector2.One, 0.25f)
                 .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
                break;

            default:
                return;
        }

        body.SetMeta("jinx_tween", t);
    }

    // ---- Attack: play the clip for her current weapon, fire the sound + effect on the shooting frame ----
    private static void AttackAnim(NCreature node, Node2D body)
    {
        var a = JinxAnim.Get(node);
        bool playing = a != null && a.Visible && a.IsPlaying();

        Atk atk;
        if (JinxWeaponLook.IsZapper(node.Entity))
        {
            // keep the same Zapper clip if she is already playing one, otherwise alternate
            if (playing && a!.Animation == "zapper1") atk = Zapper1;
            else if (playing && a!.Animation == "zapper2") atk = Zapper2;
            else { _zapperAlt = !_zapperAlt; atk = _zapperAlt ? Zapper1 : Zapper2; }
        }
        else if (JinxWeaponLook.IsRocket(node.Entity) || node.Entity.HasPower<FishbonesPower>()) atk = Fishbones;
        else atk = PowPow;

        if (a == null || !a.Visible) { Fire(body, atk); return; }

        // Same clip already playing (multi-hit attack): do NOT restart it.
        if (playing && a.Animation == atk.Clip)
        {
            if (a.Frame >= atk.Fire)
            {
                a.Frame = atk.Fire;          // back to the firing pose, keep shooting
                Fire(body, atk);
            }
            else QueueShot(node, body, a, atk, (atk.Fire - a.Frame) / ClipFps);   // still winding up: shoot when she gets there
            return;
        }

        JinxAnim.Start(node, atk.Clip);
        if (atk.Fire <= 0) Fire(body, atk);
        else QueueShot(node, body, a, atk, atk.Fire / ClipFps);
    }

    private static void QueueShot(NCreature node, Node2D body, AnimatedSprite2D a, Atk atk, float delay)
    {
        node.GetTree().CreateTimer(delay).Timeout += () =>
        {
            if (!GodotObject.IsInstanceValid(node) || !GodotObject.IsInstanceValid(body)) return;
            if (GodotObject.IsInstanceValid(a) && a.Visible && a.Animation == atk.Clip) Fire(body, atk);
        };
    }

    private static void Fire(Node2D body, Atk atk)
    {
        switch (atk.Kind)
        {
            case "zap":
                JinxSfx.Play(body, "jinx_zapper.wav");
                ZapSpark(body, atk.Muzzle);
                break;
            case "fish":
                JinxSfx.Play(body, "jinx_fishbones.wav");
                RocketBlast(body, atk.Muzzle);
                break;
            default:
                JinxSfx.Play(body, "jinx_powpow.wav");
                MuzzleFlash(body, atk.Muzzle);
                break;
        }
    }

    // A quick yellow-white star at the barrel that swells and fades.
    private static void MuzzleFlash(Node2D body, Vector2 pos)
    {
        var mat = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };
        var flash = new Node2D { Position = pos, ZIndex = 5, Scale = new Vector2(0.27f, 0.27f) };
        flash.AddChild(new Polygon2D { Polygon = Star(34f, 12f, 8), Color = new Color(1f, 0.75f, 0.25f), Material = mat });
        flash.AddChild(new Polygon2D { Polygon = Star(18f, 7f, 8), Color = new Color(1f, 1f, 0.9f), Material = mat });
        flash.Rotation = (float)GD.RandRange(0.0, Math.PI);
        body.AddChild(flash);

        var ft = flash.CreateTween();
        ft.SetParallel(true);
        ft.TweenProperty(flash, "scale", new Vector2(0.88f, 0.88f), 0.12f).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
        ft.TweenProperty(flash, "modulate:a", 0f, 0.12f);
        ft.Chain().TweenCallback(Callable.From(flash.QueueFree));
    }

    private static Vector2[] Star(float outer, float inner, int points)
    {
        var pts = new Vector2[points * 2];
        for (int i = 0; i < pts.Length; i++)
        {
            float r = (i % 2 == 0) ? outer : inner;
            float a = i * Mathf.Pi / points;
            pts[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
        }
        return pts;
    }

    // Rocket launch: a big fireball at the muzzle plus a puff of smoke that drifts up.
    private static void RocketBlast(Node2D body, Vector2 pos)
    {
        var add = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };

        var fire = new Node2D { Position = pos, ZIndex = 5, Scale = new Vector2(0.2f, 0.2f) };
        fire.AddChild(new Polygon2D { Polygon = Star(90f, 28f, 10), Color = new Color(1f, 0.35f, 0.05f), Material = add });
        fire.AddChild(new Polygon2D { Polygon = Circle(46f, 20), Color = new Color(1f, 0.6f, 0.15f), Material = add });
        fire.AddChild(new Polygon2D { Polygon = Circle(24f, 16), Color = new Color(1f, 0.95f, 0.7f), Material = add });
        fire.Rotation = (float)GD.RandRange(0.0, Math.PI);
        body.AddChild(fire);

        var ft = fire.CreateTween();
        ft.SetParallel(true);
        ft.TweenProperty(fire, "scale", new Vector2(1.0f, 1.0f), 0.2f)
        .SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
        ft.TweenProperty(fire, "modulate:a", 0f, 0.2f);
        ft.Chain().TweenCallback(Callable.From(fire.QueueFree));

        var smoke = new Polygon2D
        {
            Polygon = Circle(40f, 20),
            Color = new Color(0.55f, 0.55f, 0.6f, 0.7f),
            Position = pos,
            ZIndex = 4,
            Scale = new Vector2(0.34f, 0.34f),
        };
        body.AddChild(smoke);

        var st = smoke.CreateTween();
        st.SetParallel(true);
        st.TweenProperty(smoke, "scale", new Vector2(1.5f, 1.5f), 0.7f)
        .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
        st.TweenProperty(smoke, "position", pos + new Vector2(-20f, -40f), 0.7f);
        st.TweenProperty(smoke, "modulate:a", 0f, 0.55f).SetDelay(0.15f);
        st.Chain().TweenCallback(Callable.From(smoke.QueueFree));
    }

    // Zapper: a small blue spark with a few jagged bolts shooting forward.
    private static void ZapSpark(Node2D body, Vector2 pos)
    {
        var add = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };
        var spark = new Node2D { Position = pos, ZIndex = 5, Scale = new Vector2(0.34f, 0.34f) };
        spark.AddChild(new Polygon2D { Polygon = Star(70f, 20f, 8), Color = new Color(0.3f, 0.75f, 1f), Material = add });
        spark.AddChild(new Polygon2D { Polygon = Star(36f, 12f, 8), Color = new Color(0.9f, 1f, 1f), Material = add });

        for (int b = 0; b < 5; b++)
        {
            float ang = (float)GD.RandRange(-0.9, 0.9);
            var dir = Vector2.Right.Rotated(ang);
            var perp = new Vector2(-dir.Y, dir.X);
            var pts = new Vector2[6];
            for (int i = 1; i < 6; i++)
                pts[i] = dir * (i * 38f) + perp * (float)GD.RandRange(-16.0, 16.0);
            spark.AddChild(new Line2D { Points = pts, Width = 6f, DefaultColor = new Color(0.75f, 0.95f, 1f), Material = add });
        }
        body.AddChild(spark);

        var st = spark.CreateTween();
        st.SetParallel(true);
        st.TweenProperty(spark, "scale", new Vector2(1.0f, 1.0f), 0.25f)
          .SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
        st.TweenProperty(spark, "modulate:a", 0f, 0.25f).SetDelay(0.05f);
        st.Chain().TweenCallback(Callable.From(spark.QueueFree));
    }

    private static Vector2[] Circle(float radius, int points)
    {
        var pts = new Vector2[points];
        for (int i = 0; i < points; i++)
        {
            float a = i * Mathf.Tau / points;
            pts[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius;
        }
        return pts;
    }
}

// Revive: stand her back up once the game's fade has hidden her.
[HarmonyPatch(typeof(NCreature), nameof(NCreature.StartReviveAnim))]
public static class JinxRevivePatch
{
    public static void Postfix(NCreature __instance)
    {
        var body = JinxReactionPatch.GetBody(__instance);
        if (body == null) return;

        JinxReactionPatch.KillOld(body);
        var t = body.CreateTween();
        t.TweenInterval(0.2f);
        t.TweenCallback(Callable.From(() =>
        {
            body.Rotation = 0f;
            body.Position = Vector2.Zero;
            body.Modulate = Colors.White;
        }));
        body.SetMeta("jinx_tween", t);
    }
}
