using JinxMod.JinxModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace JinxMod.JinxModCode.Potions;

// Common: gain Block
public class JinxFizzyPop : JinxModPotion
{
    public override PotionRarity Rarity => PotionRarity.Common;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.AnyPlayer;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(12m, ValueProp.Unpowered)];

    public override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block)];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        PotionModel.AssertValidForTargetedPotion(target);
        await CreatureCmd.GainBlock(target, DynamicVars.Block, null);
    }
}

// Uncommon: gain Vigor
public class JinxSparkBrew : JinxModPotion
{
    public override PotionRarity Rarity => PotionRarity.Uncommon;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.AnyPlayer;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<VigorPower>(10m)];

    public override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VigorPower>()];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        PotionModel.AssertValidForTargetedPotion(target);
        await PowerCmd.Apply<VigorPower>(choiceContext, target, DynamicVars["VigorPower"].BaseValue, target, null);
    }
}

// Rare: instantly equip Fishbones
public class JinxRocketFuel : JinxModPotion
{
    public override PotionRarity Rarity => PotionRarity.Rare;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.AnyPlayer;

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        PotionModel.AssertValidForTargetedPotion(target);
        if (target.HasPower<PowPowPower>())
        {
            await PowerCmd.Remove<PowPowPower>(target);
        }
        await PowerCmd.Apply<FishbonesPower>(choiceContext, target, 1m, target, null);
    }

    public override IEnumerable<IHoverTip> ExtraHoverTips =>
    [HoverTipFactory.FromPower<FishbonesPower>()];
}

// Common: equip Pow-Pow and draw (the mirror of Rocket Fuel).
public class JinxPowPowOil : JinxModPotion
{
    public override PotionRarity Rarity => PotionRarity.Common;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.AnyPlayer;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        PotionModel.AssertValidForTargetedPotion(target);
        if (target.HasPower<FishbonesPower>())
        {
            await PowerCmd.Remove<FishbonesPower>(target);
        }
        if (!target.HasPower<PowPowPower>())
        {
            await PowerCmd.Apply<PowPowPower>(choiceContext, target, 1m, target, null);
        }
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, target.Player!);
    }

    public override IEnumerable<IHoverTip> ExtraHoverTips =>
    [HoverTipFactory.FromPower<PowPowPower>()];
}

// Uncommon: energy and Vigor.
public class JinxOverclockSoda : JinxModPotion
{
    public override PotionRarity Rarity => PotionRarity.Uncommon;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.AnyPlayer;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(2), new PowerVar<VigorPower>(4m)];

    public override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VigorPower>()];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        PotionModel.AssertValidForTargetedPotion(target);
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, target.Player!);
        await PowerCmd.Apply<VigorPower>(choiceContext, target, DynamicVars["VigorPower"].BaseValue, target, null);
    }
}