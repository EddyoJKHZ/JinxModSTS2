using System;
using System.Linq;
using JinxMod.JinxModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;


namespace JinxMod.JinxModCode.Cards;

// Pow-Pow: powPowHits x powPowDamage on the chosen target.
// Fishbones: fishbonesDamage on the chosen target, plus fishbonesSplash to every other enemy (0 = none).
// The "up" values are what each number gains when the card is upgraded.
public abstract class JinxGunCard(
    int cost, CardRarity rarity,
    int powPowDamage, int powPowHits, int fishbonesDamage, int fishbonesSplash = 0,
    int upHits = 0, int upPowPowDamage = 0, int upFishbones = 0, int upSplash = 0)
    : JinxModCard(cost, CardType.Attack, rarity, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(powPowDamage, ValueProp.Move),
        new RepeatVar(powPowHits),
        new DamageVar("FishbonesDamage", fishbonesDamage, ValueProp.Move),
        new DamageVar("FishbonesSplash", fishbonesSplash, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        if (Owner.Creature.HasPower<FishbonesPower>())
        {
            await DamageCmd.Attack(DynamicVars["FishbonesDamage"].BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target).Execute(choiceContext);

            if (fishbonesSplash > 0)
            {
                var others = CombatState!.HittableEnemies.Where(e => e != cardPlay.Target).ToList();
                foreach (Creature enemy in others)
                {
                    await DamageCmd.Attack(DynamicVars["FishbonesSplash"].BaseValue).FromCard(this, cardPlay).Targeting(enemy).Execute(choiceContext);
                }
            }
        }
        else
        {
            // Keep this as separate attacks per hit: Vigor only applies to the first hit this way (balance depends on it).
            for (int i = 0; i < DynamicVars.Repeat.IntValue; i++)
            {
                await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target).Execute(choiceContext);
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Repeat.UpgradeValueBy(upHits);
        DynamicVars.Damage.UpgradeValueBy(upPowPowDamage);
        DynamicVars["FishbonesDamage"].UpgradeValueBy(upFishbones);
        DynamicVars["FishbonesSplash"].UpgradeValueBy(upSplash);
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<PowPowPower>(), HoverTipFactory.FromPower<FishbonesPower>()];
}

// Starter (Strike tag so base-game Strike effects work on it): 3x2 vs 6, upgrades to 3x3 vs 9.
public class JinxStrike() : JinxGunCard(1, CardRarity.Basic, powPowDamage: 3, powPowHits: 2, fishbonesDamage: 6, upHits: 1, upFishbones: 3)
{
    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { CardTag.Strike };
}

// Commons
public class JinxRevUp() : JinxGunCard(1, CardRarity.Common, powPowDamage: 2, powPowHits: 4, fishbonesDamage: 9, upHits: 1, upFishbones: 2) { }
public class JinxLooseRounds() : JinxGunCard(1, CardRarity.Common, powPowDamage: 4, powPowHits: 2, fishbonesDamage: 9, upHits: 1, upFishbones: 4) { }
public class JinxCheapShot() : JinxGunCard(0, CardRarity.Common, powPowDamage: 2, powPowHits: 2, fishbonesDamage: 5, upHits: 1, upFishbones: 2) { }
public class JinxHeavyBarrel() : JinxGunCard(2, CardRarity.Common, powPowDamage: 3, powPowHits: 4, fishbonesDamage: 14, upHits: 1, upFishbones: 3) { }

// Uncommons
public class JinxOverheat() : JinxGunCard(2, CardRarity.Uncommon, powPowDamage: 2, powPowHits: 7, fishbonesDamage: 14, upHits: 1, upFishbones: 3) { }
public class JinxBigBoom() : JinxGunCard(1, CardRarity.Uncommon, powPowDamage: 4, powPowHits: 1, fishbonesDamage: 12, upPowPowDamage: 2, upFishbones: 3) { }
public class JinxBlastRadius() : JinxGunCard(2, CardRarity.Uncommon, powPowDamage: 3, powPowHits: 3, fishbonesDamage: 14, fishbonesSplash: 8, upHits: 1, upFishbones: 3, upSplash: 2) { }