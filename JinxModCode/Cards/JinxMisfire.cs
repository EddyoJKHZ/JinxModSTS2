using System;
using System.Collections.Generic;
using JinxMod.JinxModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace JinxMod.JinxModCode.Cards;

// GoodOdds% chance to deal the big hit, otherwise the small hit.
public class JinxMisfire() : JinxModCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(14m, ValueProp.Move),
        new DamageVar("SmallDamage", 5m, ValueProp.Move),
        new DynamicVar("GoodOdds", 55m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        // A list of 20 outcomes: GoodOdds / 5 of them are good (55 -> 11 of 20, 70 -> 14 of 20).
        int good = DynamicVars["GoodOdds"].IntValue / 5;
        var outcomes = new List<bool>();
        for (int i = 0; i < 20; i++)
        {
            outcomes.Add(i < good);
        }

        bool hitBig = Owner.RunState.Rng.CombatTargets.NextItem(outcomes) == true;

        decimal damage = hitBig ? DynamicVars.Damage.BaseValue : DynamicVars["SmallDamage"].BaseValue;
        await DamageCmd.Attack(damage).FromCard(this, cardPlay).Targeting(cardPlay.Target).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["GoodOdds"].UpgradeValueBy(15m);
    }
}