using System.Collections.Generic;
using Godot;
using HarmonyLib;
using JinxMod.JinxModCode.Powers;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using JinxCharacter = JinxMod.JinxModCode.Character.JinxMod;

namespace JinxMod.JinxModCode.Patches;

// Picks which Jinx picture to show: gun, Zapper pose, and the smoke that hides a gun swap.
public static class JinxWeaponLook
{
    private const string PowPowTex    = "res://JinxMod/images/combat/jinx_powpow.png";
    private const string FishbonesTex = "res://JinxMod/images/combat/jinx_fishbones.png";
    private const string ZapperTex    = "res://JinxMod/images/combat/jinx_zapper.png";
    private const string DefaultTex   = "res://JinxMod/images/combat/jinx_combat.png";

    private const float PoofSwapDelay = 0.12f;                    // picture changes this long after the smoke starts
    private static readonly Vector2 PoofCenter = new(0f, -122f);  // middle of her body, from her feet

    private static readonly HashSet<Creature> _zapper = new();

    public static bool IsZapper(Creature c) => _zapper.Contains(c);

    // ---- Rocket pose (cards that fire rockets use the Fishbones animation whatever gun she holds) ----
    private static readonly HashSet<Creature> _rocket = new();
    public static bool IsRocket(Creature c) => _rocket.Contains(c);
    public static void SetRocket(Creature c) => _rocket.Add(c);
    public static void ClearRocketAfter(Creature c, float seconds)
    {
        var node = NCombatRoom.Instance?.GetCreatureNode(c);
        if (node == null) { _rocket.Remove(c); return; }
        node.GetTree().CreateTimer(seconds).Timeout += () => _rocket.Remove(c);
    }

    // ---- Zapper pose (shown by the Attack reaction, cleared shortly after) ----
    public static void SetZapper(Creature c) => _zapper.Add(c);

    public static void ClearZapperAfter(Creature c, float seconds)
    {
        var node = NCombatRoom.Instance?.GetCreatureNode(c);
        if (node == null) { _zapper.Remove(c); return; }
        node.GetTree().CreateTimer(seconds).Timeout += () =>
        {
            _zapper.Remove(c);
            if (GodotObject.IsInstanceValid(node)) Apply(node);
        };
    }

    // ---- Picture choice ----
    private static string WeaponPath(Creature c) =>
        c.HasPower<FishbonesPower>() ? FishbonesTex
        : c.HasPower<PowPowPower>()  ? PowPowTex
        : DefaultTex;

    // Called when a gun power is applied. Swapping one gun for the other gets a smoke cloud.
    public static void Refresh(Creature creature)
    {
        var node = NCombatRoom.Instance?.GetCreatureNode(creature);
        if (node == null) return;

        var sprite = node.Visuals?.GetNodeOrNull<Sprite2D>("%Visuals/Sprite");
        string? current = sprite?.Texture?.ResourcePath;
        string wanted = WeaponPath(creature);

        bool gunSwap = current != null && current != wanted
                       && (current == PowPowTex || current == FishbonesTex)
                       && (wanted == PowPowTex || wanted == FishbonesTex);
        if (gunSwap)
        {
            JinxSfx.Play(node, "jinx_swap.wav");
            SpawnPoof(node);
            node.GetTree().CreateTimer(PoofSwapDelay).Timeout += () =>
            {
                if (GodotObject.IsInstanceValid(node)) Apply(node);
            };
            return;
        }
        Apply(node);
    }

    public static void Apply(NCreature node)
    {
        if (node.Entity?.Player?.Character is not JinxCharacter) return;
        var skinAnim = JinxAnim.Get(node);
        if (skinAnim != null) { JinxSkinFrames.Ensure(skinAnim, JinxSkinFrames.IsMine(node)); JinxAnim.Idle(node); return; }
        var sprite = node.Visuals?.GetNodeOrNull<Sprite2D>("%Visuals/Sprite");
        if (sprite == null) return;

        var c = node.Entity;
        string path = WeaponPath(c);
        if (_zapper.Contains(c) && ResourceLoader.Exists(ZapperTex)) path = ZapperTex;
        if (!ResourceLoader.Exists(path)) return;

        var tex = GD.Load<Texture2D>(path);
        sprite.Texture = tex;
        sprite.Offset = new Vector2(0, -tex.GetHeight() / 2f);
    }

    // ---- Swap smoke ----
    private static void SpawnPoof(NCreature node)
    {
        var body = JinxReactionPatch.GetBody(node);
        if (body == null) return;

        var rng = new RandomNumberGenerator();
        rng.Randomize();
        var cloud = new Node2D { Position = PoofCenter, ZIndex = 6, Scale = new Vector2(0.27f, 0.27f) };
        for (int i = 0; i < 7; i++)
        {
            float g = 0.7f + rng.Randf() * 0.25f;
            cloud.AddChild(new Polygon2D
            {
                Polygon = Disc(54f + rng.Randf() * 24f, 20),
                Color = new Color(g, g, g + 0.05f, 0.95f),
                Position = new Vector2(rng.RandfRange(-88f, 88f), rng.RandfRange(-122f, 122f)),
            });
        }
        body.AddChild(cloud);

        var t = cloud.CreateTween();
        t.SetParallel(true);
        t.TweenProperty(cloud, "scale", new Vector2(1.08f, 1.08f), 0.45f)
         .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
        t.TweenProperty(cloud, "position:y", PoofCenter.Y - 20f, 0.55f);
        t.TweenProperty(cloud, "modulate:a", 0f, 0.35f).SetDelay(0.2f);
        t.Chain().TweenCallback(Callable.From(cloud.QueueFree));
    }

    private static Vector2[] Disc(float radius, int points)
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

// Set the right picture when the creature first appears in a fight.
[HarmonyPatch(typeof(NCreature), nameof(NCreature._Ready))]
public static class JinxWeaponReadyPatch
{
    public static void Postfix(NCreature __instance) => JinxWeaponLook.Apply(__instance);
}