using System.Collections.Generic;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using JinxCharacter = JinxMod.JinxModCode.Character.JinxMod;

namespace JinxMod.JinxModCode.Patches;

// Swaps Ironclad's shop figure for the Jinx picture when the player is Jinx.
[HarmonyPatch(typeof(NMerchantRoom), "AfterRoomIsLoaded")]
public static class JinxMerchantPatch
{
    private const float TargetHeight = 450f;   // how tall she is in the shop
    private const float OffsetX = 0f;          // nudge left (-) or right (+)
    private const float OffsetY = 0f;          // nudge up (-) or down (+)

    public static void Postfix(NMerchantRoom __instance, List<Player> ____players)
    {
        var visuals = __instance.PlayerVisuals;
        for (int i = 0; i < ____players.Count && i < visuals.Count; i++)
        {
            if (____players[i].Character is not JinxCharacter) continue;

            var merchant = visuals[i];
            Vector2 feet = Vector2.Zero;
            if (merchant.GetChildCount() > 0 && merchant.GetChild(0) is Node2D spine)
            {
                feet = spine.Position;
                spine.Visible = false;   // keep it in the scene, the game still talks to it
            }

            var tex = GD.Load<Texture2D>("res://JinxMod/images/combat/jinx_combat.png");
            float s = TargetHeight / tex.GetHeight();
            merchant.AddChild(new Sprite2D
            {
                Texture = tex,
                Position = feet + new Vector2(OffsetX, OffsetY),
                Scale = new Vector2(s, s),
                Offset = new Vector2(0, -tex.GetHeight() / 2f),
            });
        }
    }
}