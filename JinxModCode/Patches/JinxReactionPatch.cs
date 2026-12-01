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
    private const float RecoilDistance = 40f;   // attack: how far she is pushed back
    private const float FlinchDistance = 30f;   // hit: how far she is knocked back
    private const float HopHeight      = 30f;   // skill: how high she hops
    private const float RecoilFishbones = 90f;   // Fishbones: how far she is pushed back
    private const float FishbonesTilt   = 5f;    // Fishbones: how far she leans back, in degrees
    private const float PowerUpScale   = 1.08f; // power: how much she puffs up

    // Where the barrel is, measured from her feet: x right, y negative = up.
    private static readonly Vector2 BarrelPowPow    = new(250f, -160);
    private static readonly Vector2 BarrelFishbones = new(150f, -230);
    private static readonly Vector2 BarrelZapper = new(235f, -270f);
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
                if (JinxWeaponLook.IsZapper(__instance.Entity))
                {
                    JinxWeaponLook.Apply(__instance);
                    JinxSfx.Play(body, "jinx_zapper.wav");
                    ZapSpark(body, BarrelZapper);
                    t = body.CreateTween();
                    t.TweenProperty(body, "position:x", -12f, 0.04f)
                    .SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
                    t.TweenProperty(body, "position:x", 0f, 0.2f)
                    .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
                }
                else if (__instance.Entity.HasPower<FishbonesPower>())
                {
                    JinxSfx.Play(body, "jinx_fishbones.wav");
                    RocketBlast(body, BarrelFishbones);
                    t = body.CreateTween();
                    t.SetParallel(true);
                    t.TweenProperty(body, "position:x", -RecoilFishbones, 0.06f)
                    .SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
                    t.TweenProperty(body, "rotation", Mathf.DegToRad(-FishbonesTilt), 0.06f)
                    .SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
                    t.Chain().TweenProperty(body, "position:x", 0f, 0.4f)
                    .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
                    t.TweenProperty(body, "rotation", 0f, 0.4f)
                    .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
                }
                else
                {
                    JinxSfx.Play(body, "jinx_powpow.wav");
                    MuzzleFlash(body, BarrelPowPow);
                    t = body.CreateTween();
                    t.TweenProperty(body, "position:x", -RecoilDistance, 0.05f)
                    .SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
                    t.TweenProperty(body, "position:x", 0f, 0.25f)
                    .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
                }
                break;

            case "Hit":
                t = body.CreateTween();
                t.SetParallel(true);
                t.TweenProperty(body, "position:x", -FlinchDistance, 0.06f);
                t.TweenProperty(body, "modulate", new Color(1f, 0.45f, 0.45f), 0.06f);
                t.Chain().TweenProperty(body, "position:x", 0f, 0.25f)
                 .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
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

    // A quick yellow-white star at the barrel that swells and fades.
    private static void MuzzleFlash(Node2D body, Vector2 pos)
    {
        var mat = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };
        var flash = new Node2D { Position = pos, ZIndex = 5, Scale = new Vector2(0.4f, 0.4f) };
        flash.AddChild(new Polygon2D { Polygon = Star(34f, 12f, 8), Color = new Color(1f, 0.75f, 0.25f), Material = mat });
        flash.AddChild(new Polygon2D { Polygon = Star(18f, 7f, 8), Color = new Color(1f, 1f, 0.9f), Material = mat });
        flash.Rotation = (float)GD.RandRange(0.0, Math.PI);
        body.AddChild(flash);

        var ft = flash.CreateTween();
        ft.SetParallel(true);
        ft.TweenProperty(flash, "scale", new Vector2(1.3f, 1.3f), 0.12f).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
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

        var fire = new Node2D { Position = pos, ZIndex = 5, Scale = new Vector2(0.3f, 0.3f) };
        fire.AddChild(new Polygon2D { Polygon = Star(90f, 28f, 10), Color = new Color(1f, 0.35f, 0.05f), Material = add });
        fire.AddChild(new Polygon2D { Polygon = Circle(46f, 20), Color = new Color(1f, 0.6f, 0.15f), Material = add });
        fire.AddChild(new Polygon2D { Polygon = Circle(24f, 16), Color = new Color(1f, 0.95f, 0.7f), Material = add });
        fire.Rotation = (float)GD.RandRange(0.0, Math.PI);
        body.AddChild(fire);

        var ft = fire.CreateTween();
        ft.SetParallel(true);
        ft.TweenProperty(fire, "scale", new Vector2(1.5f, 1.5f), 0.2f)
        .SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
        ft.TweenProperty(fire, "modulate:a", 0f, 0.2f);
        ft.Chain().TweenCallback(Callable.From(fire.QueueFree));

        var smoke = new Polygon2D
        {
            Polygon = Circle(40f, 20),
            Color = new Color(0.55f, 0.55f, 0.6f, 0.7f),
            Position = pos,
            ZIndex = 4,
            Scale = new Vector2(0.5f, 0.5f),
        };
        body.AddChild(smoke);

        var st = smoke.CreateTween();
        st.SetParallel(true);
        st.TweenProperty(smoke, "scale", new Vector2(2.2f, 2.2f), 0.7f)
        .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
        st.TweenProperty(smoke, "position", pos + new Vector2(-30f, -60f), 0.7f);
        st.TweenProperty(smoke, "modulate:a", 0f, 0.55f).SetDelay(0.15f);
        st.Chain().TweenCallback(Callable.From(smoke.QueueFree));
    }

// Zapper: a small blue spark with a few jagged bolts shooting forward.
private static void ZapSpark(Node2D body, Vector2 pos)
{
    var add = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };
    var spark = new Node2D { Position = pos, ZIndex = 5, Scale = new Vector2(0.5f, 0.5f) };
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
    st.TweenProperty(spark, "scale", new Vector2(1.5f, 1.5f), 0.25f)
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

    // Death: she falls over backwards and greys out.
    [HarmonyPatch(typeof(NCreature), nameof(NCreature.StartDeathAnim))]
    public static class JinxDeathPatch
    {
        private const float FallAngle = -80f;   // degrees; negative = falls backwards

        public static void Postfix(NCreature __instance, ref float __result)
        {
            var body = JinxReactionPatch.GetBody(__instance);
            if (body == null) return;

            JinxReactionPatch.KillOld(body);
            var t = body.CreateTween();
            t.SetParallel(true);
            t.TweenProperty(body, "rotation", Mathf.DegToRad(FallAngle), 0.7f)
            .SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
            t.TweenProperty(body, "position:x", -40f, 0.7f);
            t.TweenProperty(body, "modulate", new Color(0.5f, 0.5f, 0.55f), 0.7f);
            body.SetMeta("jinx_tween", t);

            __result = Math.Max(__result, 0.8f);   // tell the game the death animation takes time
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