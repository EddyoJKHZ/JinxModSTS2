using JinxMod.JinxModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace JinxMod.JinxModCode.Cards;

// Whenever you swap guns, a random effect. Level 1 normally, level 2 upgraded (see SwapRoulettePower).
public class JinxSwapRoulette() : JinxModCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<SwapRoulettePower>(1m),
        new DynamicVar("RouletteDamage", SwapRoulettePower.DamageFor(1)),
        new DynamicVar("RouletteBlock", SwapRoulettePower.BlockFor(1)),
        new DynamicVar("RouletteCards", SwapRoulettePower.CardsFor(1)),
        new DynamicVar("RouletteVigor", SwapRoulettePower.VigorFor(1))
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SwapRoulettePower>(choiceContext, Owner.Creature, DynamicVars["SwapRoulettePower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["SwapRoulettePower"].UpgradeValueBy(1m);
        DynamicVars["RouletteDamage"].UpgradeValueBy(SwapRoulettePower.DamageFor(2) - SwapRoulettePower.DamageFor(1));
        DynamicVars["RouletteBlock"].UpgradeValueBy(SwapRoulettePower.BlockFor(2) - SwapRoulettePower.BlockFor(1));
        DynamicVars["RouletteCards"].UpgradeValueBy(SwapRoulettePower.CardsFor(2) - SwapRoulettePower.CardsFor(1));
        DynamicVars["RouletteVigor"].UpgradeValueBy(SwapRoulettePower.VigorFor(2) - SwapRoulettePower.VigorFor(1));
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.Static(StaticHoverTip.Block), HoverTipFactory.FromPower<VigorPower>()];
}

// At the start of your turn, deal damage to a random enemy (not affected by Strength or Vigor).
public class JinxLooseCannon() : JinxModCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<LooseCannonPower>(6m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<LooseCannonPower>(choiceContext, Owner.Creature, DynamicVars["LooseCannonPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["LooseCannonPower"].UpgradeValueBy(2m);
    }
}