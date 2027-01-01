using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Runs;

namespace JinxMod.JinxModCode.Patches;

// Swaps Jinx's animation frames for the chosen skin (combat and shop only).
public static class JinxSkinFrames
{
    private static readonly Dictionary<string, SpriteFrames?> _cache = new();

    // In multiplayer only your own Jinx wears your skin; other players' Jinx stay default on your screen.
    public static bool IsMine(NCreature node)
    {
        try
        {
            var me = LocalContext.GetMe(RunManager.Instance.DebugOnlyGetState());
            return node.Entity?.Player == me;
        }
        catch { return true; }
    }

    private static SpriteFrames? Load(string skin)
    {
        if (_cache.TryGetValue(skin, out var cached)) return cached;
        string path = $"res://JinxMod/skins/{skin}_frames.tres";
        var frames = ResourceLoader.Exists(path) ? GD.Load<SpriteFrames>(path) : null;
        _cache[skin] = frames;
        return frames;
    }

    // Puts the right frames on the sprite. Skins that have no animations yet keep the default ones.
    public static void Ensure(AnimatedSprite2D a, bool mine)
    {
        string want = mine ? JinxSkins.Current : "default";
        string have = a.HasMeta("jinx_skin") ? a.GetMeta("jinx_skin").AsString() : "default";
        if (want == have) return;

        if (!a.HasMeta("jinx_default_frames")) a.SetMeta("jinx_default_frames", a.SpriteFrames);

        SpriteFrames? frames = want == "default"
            ? a.GetMeta("jinx_default_frames").As<SpriteFrames>()
            : Load(want);
        if (frames == null) return;

        string current = a.Animation;
        bool wasPlaying = a.IsPlaying();
        a.SpriteFrames = frames;
        a.SetMeta("jinx_skin", want);

        string clip = frames.HasAnimation(current) ? current
                    : frames.HasAnimation("idle") ? "idle" : "shop_idle";
        if (wasPlaying || !frames.HasAnimation(current)) a.Play(clip);
    }
}
