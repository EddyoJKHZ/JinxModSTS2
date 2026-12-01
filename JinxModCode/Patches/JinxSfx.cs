using Godot;

namespace JinxMod.JinxModCode.Patches;

// Plays one of our own sound files (res://JinxMod/audio/...). Visual/audio only, so it can't desync multiplayer.
public static class JinxSfx
{
    public static void Play(Node parent, string file, float volumeDb = 0f)
    {
        var stream = GD.Load<AudioStream>("res://JinxMod/audio/" + file);
        if (stream == null || !GodotObject.IsInstanceValid(parent)) return;

        var player = new AudioStreamPlayer { Stream = stream, VolumeDb = volumeDb };
        // Use the game's sound-effects volume channel if it has one, so the SFX slider works.
        if (AudioServer.GetBusIndex("SFX") >= 0) player.Bus = "SFX";
        parent.AddChild(player);
        player.Finished += player.QueueFree;
        player.Play();
    }
}