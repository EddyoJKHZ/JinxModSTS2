using System;
using Godot;
using HarmonyLib;
using JinxMod.JinxModCode.Powers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using JinxCharacter = JinxMod.JinxModCode.Character.JinxMod;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models.Powers;
using JinxMod.JinxModCode.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands.Builders;

[HarmonyPatch(typeof(VigorPower), nameof(VigorPower.ModifyDamageAdditive))]
public static class JinxVigorPatch
{
    [HarmonyPostfix]
    public static void Postfix(Creature? dealer, CardModel? cardSource, ref decimal __result)
    {
        if (dealer != null && dealer.HasPower<PowPowPower>() && (cardSource == null || cardSource is JinxGunCard))
        {
            __result = 0m;
        }
    }
}
