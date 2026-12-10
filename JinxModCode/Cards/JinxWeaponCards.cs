using System;
using System.Linq;
using JinxMod.JinxModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using JinxMod.JinxModCode.Relics;

namespace JinxMod.JinxModCode.Cards;

// Shared swap logic.
public static class Weapons
{
    public static async Task Swap(PlayerChoiceContext choiceContext, Creature me, CardModel source)
    {
        if (me.HasPower<FishbonesPower>())
        {
            await PowerCmd.Remove<FishbonesPower>(me);
            await PowerCmd.Apply<PowPowPower>(choiceContext, me, 1m, me, source);
        }
        else
        {
            if (me.HasPower<PowPowPower>())
            {
                await PowerCmd.Remove<PowPowPower>(me);
            }
            await PowerCmd.Apply<FishbonesPower>(choiceContext, me, 1m, me, source);
        }

        // Maximum Chaos: gain Vigor on every swap.
        var chaos = me.GetPower<MaximumChaosPower>();
        if (chaos != null)
        {
            await PowerCmd.Apply<VigorPower>(choiceContext, me, chaos.Amount, me, source);
        }

        // Gun Juggler: energy on the first swap each turn.
        var juggler = me.GetPower<GunJugglerPower>();
        if (juggler != null && !juggler.UsedThisTurn)
        {
            juggler.UsedThisTurn = true;
            await PlayerCmd.GainEnergy(juggler.Amount, me.Player!);
        }

        // Relics that care about swapping.
        var tape = me.Player!.GetRelic<DuctTape>();
        if (tape != null) await tape.OnSwap();
        var detonator = me.Player!.GetRelic<DynamiteBundle>();
        if (detonator != null) await detonator.OnSwap(source.CombatState!);

        // Rocket Factory: a Mini Rocket whenever you swap to Fishbones.
        var factory = me.GetPower<RocketFactoryPower>();
        if (factory != null && me.HasPower<FishbonesPower>())
        {
            await JinxMiniRocket.CreateInHand(me.Player!, (int)factory.Amount, source.CombatState!);
        }

        // Swap Roulette: a random effect on every swap.
        var roulette = me.GetPower<SwapRoulettePower>();
        if (roulette != null)
        {
            await roulette.Spin(choiceContext);
        }

                // Overdrive: every few swaps, gain Strength.
        var overdrive = me.GetPower<OverdrivePower>();
        if (overdrive != null)
        {
            await overdrive.OnSwap(choiceContext);
        }
    }
}

// Zap!: deal damage and apply Weak (its own gun, no weapon split).
public class JinxZap() : JinxModCard(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(5m, ValueProp.Move),
        new PowerVar<WeakPower>(1m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<WeakPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        JinxMod.JinxModCode.Patches.JinxWeaponLook.SetZapper(Owner.Creature);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target).Execute(choiceContext);
        JinxMod.JinxModCode.Patches.JinxWeaponLook.ClearZapperAfter(Owner.Creature, 0.15f);
        await PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target, DynamicVars.Weak.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Weak.UpgradeValueBy(1m);
    }
}

// Pow-Pow: first shot at the chosen enemy, then Repeat shots at random enemies. Fishbones: one flat hit.
public class JinxScatterShot() : JinxModCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(1m, ValueProp.Move),
        new RepeatVar(5),
        new DamageVar("FishbonesDamage", 8m, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        if (Owner.Creature.HasPower<FishbonesPower>())
        {
            await DamageCmd.Attack(DynamicVars["FishbonesDamage"].BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target).Execute(choiceContext);
        }
        else
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target).Execute(choiceContext);
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(DynamicVars.Repeat.IntValue).FromCard(this, cardPlay)
                .TargetingRandomOpponents(CombatState!)
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Repeat.UpgradeValueBy(1m);
        DynamicVars["FishbonesDamage"].UpgradeValueBy(1m);
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [HoverTipFactory.FromPower<PowPowPower>(), HoverTipFactory.FromPower<FishbonesPower>()];
}

// Fishbones only.
// Swaps to Fishbones if you aren't holding it, then fires.
public class JinxSuperMegaDeathRocket() : JinxModCard(3, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(25m, ValueProp.Move),
        new DamageVar("Splash", 8m, ValueProp.Move),
        new DynamicVar("Execute", 20m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        if (!Owner.Creature.HasPower<FishbonesPower>())
        {
            await Weapons.Swap(choiceContext, Owner.Creature, this);
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target).Execute(choiceContext);

        // Execute: if the target survived with less than the threshold in HP, it dies (Block doesn't matter).
        
        var t = cardPlay.Target;
        if (!t.IsDead && t.CurrentHp * 100 < t.MaxHp * DynamicVars["Execute"].IntValue)
        {
            await DamageCmd.Attack(t.CurrentHp).FromCard(this, cardPlay).Targeting(t).Unpowered().WithNoAttackerAnim().WithHitFx(null, "event:/sfx/enemy/enemy_attacks/kaiser_crab/kaiser_crab_rocket").Execute(choiceContext);
            if (!t.IsDead) await CreatureCmd.Kill(t);
        }

        var others = CombatState!.HittableEnemies.Where(e => e != cardPlay.Target).ToList();
        foreach (Creature enemy in others)
        {
            await DamageCmd.Attack(DynamicVars["Splash"].BaseValue).FromCard(this, cardPlay).Targeting(enemy).Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
        DynamicVars["Splash"].UpgradeValueBy(2m);
        DynamicVars["Execute"].UpgradeValueBy(5m);
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<FishbonesPower>()];
}

// Pow-Pow: gain Strength. Fishbones: gain Vigor. Exhausts.
public class JinxRevEngine() : JinxModCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<StrengthPower>(2m),
        new PowerVar<VigorPower>(12m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<PowPowPower>(), HoverTipFactory.FromPower<FishbonesPower>(), HoverTipFactory.FromPower<VigorPower>(), HoverTipFactory.FromPower<StrengthPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var me = Owner.Creature;
        if (me.HasPower<FishbonesPower>())
        {
            await PowerCmd.Apply<VigorPower>(choiceContext, me, DynamicVars["VigorPower"].BaseValue, me, this);
        }
        else
        {
            await PowerCmd.Apply<StrengthPower>(choiceContext, me, DynamicVars["StrengthPower"].BaseValue, me, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["StrengthPower"].UpgradeValueBy(1m);
        DynamicVars["VigorPower"].UpgradeValueBy(4m);
    }
}

// Swap weapons, then deal damage.
public class JinxQuickDraw() : JinxModCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(5m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await Weapons.Swap(choiceContext, Owner.Creature, this);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [HoverTipFactory.FromPower<PowPowPower>(), HoverTipFactory.FromPower<FishbonesPower>()];
}

// Swaps to Pow-Pow if you're on Fishbones, then fires (the first shot is its own attack so Vigor is spent on it alone).
public class JinxHailOfBullets() : JinxModCard(3, CardType.Attack, CardRarity.Rare, TargetType.RandomEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(2m, ValueProp.Move),
        new RepeatVar(10)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.Creature.HasPower<FishbonesPower>())
        {
            await Weapons.Swap(choiceContext, Owner.Creature, this);
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).TargetingRandomOpponents(CombatState!).Execute(choiceContext);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(DynamicVars.Repeat.IntValue - 1).FromCard(this, cardPlay)
            .TargetingRandomOpponents(CombatState!)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Repeat.UpgradeValueBy(1m);
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<PowPowPower>()];
}

// Draw. Pow-Pow: gain Block. Fishbones: gain Vigor.
public class JinxWeaponCheck() : JinxModCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(1),
        new BlockVar(3m, ValueProp.Move),
        new PowerVar<VigorPower>(3m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.Static(StaticHoverTip.Block), HoverTipFactory.FromPower<PowPowPower>(), HoverTipFactory.FromPower<FishbonesPower>(), HoverTipFactory.FromPower<VigorPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);

        if (Owner.Creature.HasPower<FishbonesPower>())
        {
            await PowerCmd.Apply<VigorPower>(choiceContext, Owner.Creature, DynamicVars["VigorPower"].BaseValue, Owner.Creature, this);
        }
        else
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(2m);
        DynamicVars["VigorPower"].UpgradeValueBy(2m);
    }
}

// Fire the gun you're holding, swap, then fire the other one.
public class JinxBothBarrels() : JinxModCard(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(3m, ValueProp.Move),
        new RepeatVar(3),
        new DamageVar("FishbonesDamage", 10m, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        bool startedOnFishbones = Owner.Creature.HasPower<FishbonesPower>();

        if (startedOnFishbones) await FireFishbones(choiceContext, cardPlay);
        else await FirePowPow(choiceContext, cardPlay);

        await Weapons.Swap(choiceContext, Owner.Creature, this);

        if (startedOnFishbones) await FirePowPow(choiceContext, cardPlay);
        else await FireFishbones(choiceContext, cardPlay);
    }

    private async Task FirePowPow(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        for (int i = 0; i < DynamicVars.Repeat.IntValue; i++)
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target!).Execute(choiceContext);
        }
    }

    private async Task FireFishbones(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars["FishbonesDamage"].BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target!).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Repeat.UpgradeValueBy(1m);
        DynamicVars["FishbonesDamage"].UpgradeValueBy(3m);
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [HoverTipFactory.FromPower<PowPowPower>(), HoverTipFactory.FromPower<FishbonesPower>()];
}

// Zapper hit. Applies Weak; if the enemy was already Weak, applies Vulnerable too.
public class JinxChainZap() : JinxModCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6m, ValueProp.Move),
        new PowerVar<WeakPower>(1m),
        new PowerVar<VulnerablePower>(2m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromPower<VulnerablePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        var target = cardPlay.Target;
        bool wasWeak = target.HasPower<WeakPower>();

        JinxMod.JinxModCode.Patches.JinxWeaponLook.SetZapper(Owner.Creature);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(target).Execute(choiceContext);
        JinxMod.JinxModCode.Patches.JinxWeaponLook.ClearZapperAfter(Owner.Creature, 0.15f);

        await PowerCmd.Apply<WeakPower>(choiceContext, target, DynamicVars.Weak.BaseValue, Owner.Creature, this);
        if (wasWeak)
        {
            await PowerCmd.Apply<VulnerablePower>(choiceContext, target, DynamicVars["VulnerablePower"].BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars["VulnerablePower"].UpgradeValueBy(1m);
    }
}