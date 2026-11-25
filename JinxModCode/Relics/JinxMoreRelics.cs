using System.Linq;
using JinxMod.JinxModCode.Cards;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace JinxMod.JinxModCode.Relics;

// Common: damage to every enemy at the start of combat.
public class FlameChompers : JinxModRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(5m, ValueProp.Unpowered)];

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner.Creature) && Owner.PlayerCombatState.TurnNumber <= 1)
        {
            Flash();
            foreach (var enemy in combatState.HittableEnemies.ToList())
            {
                await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), enemy, DynamicVars.Damage.BaseValue, ValueProp.Unpowered, Owner.Creature);
            }
        }
    }
}

// Common: Block on the first swap of each combat. Called from Weapons.Swap.
public class DuctTape : JinxModRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(6m, ValueProp.Unpowered)];

    private bool _used;

    public override Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner.Creature) && Owner.PlayerCombatState.TurnNumber <= 1)
        {
            _used = false;
        }
        return Task.CompletedTask;
    }

    public async Task OnSwap()
    {
        if (_used) return;
        _used = true;
        Flash();
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, null);
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [HoverTipFactory.Static(StaticHoverTip.Block)];
}

// Uncommon: start every combat with a Mini Rocket.
public class ScrapMagnet : JinxModRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<JinxMiniRocket>()];

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner.Creature) && Owner.PlayerCombatState.TurnNumber <= 1)
        {
            Flash();
            await JinxMiniRocket.CreateInHand(Owner, 1, combatState);
        }
    }
}

// Rare: every 3rd swap in a combat damages every enemy. Called from Weapons.Swap.
public class HairTriggerDetonator : JinxModRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10m, ValueProp.Unpowered)];

    private int _swaps;

    public override Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner.Creature) && Owner.PlayerCombatState.TurnNumber <= 1)
        {
            _swaps = 0;
        }
        return Task.CompletedTask;
    }

    public async Task OnSwap(ICombatState combatState)
    {
        _swaps++;
        if (_swaps % 3 != 0) return;

        Flash();
        foreach (var enemy in combatState.HittableEnemies.ToList())
        {
            await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), enemy, DynamicVars.Damage.BaseValue, ValueProp.Unpowered, Owner.Creature);
        }
    }
}