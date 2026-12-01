using JinxMod.JinxModCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace JinxMod.JinxModCode.Relics;

// Starter relic: she begins every fight holding the minigun.
public class TrustyGuns : JinxModRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    // Remembers the last gun Jinx held, so each fight starts with it.
    private int _gun;   // 0 = Pow-Pow, 1 = Fishbones

    // Saved with the run, so the gun carries over between fights and stays in sync in multiplayer.
    [SavedProperty]
    public int Gun
    {
        get => _gun;
        set => _gun = value;
    }

    public bool FishbonesEquipped
    {
        get => Gun == 1;
        set => Gun = value ? 1 : 0;
    }

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner.Creature) && Owner.PlayerCombatState.TurnNumber <= 1)
        {
            Flash();
            if (FishbonesEquipped)
            {
                await PowerCmd.Apply<FishbonesPower>(new ThrowingPlayerChoiceContext(), Owner.Creature, 1m, Owner.Creature, null);
            }
            else
            {
                await PowerCmd.Apply<PowPowPower>(new ThrowingPlayerChoiceContext(), Owner.Creature, 1m, Owner.Creature, null);
            }
        }
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [HoverTipFactory.FromPower<PowPowPower>()];
}

// Common: heal after combat (same pattern as Burning Blood).
public class JinxBandage : JinxModRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(4m)];

    public override async Task AfterCombatVictory(CombatRoom _)
    {
        if (!Owner.Creature.IsDead)
        {
            Flash();
            await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
        }
    }
}

// Uncommon: Vigor on the first turn (same pattern as Akabeko).
public class JinxScope : JinxModRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<VigorPower>(8m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VigorPower>()];

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner.Creature) && Owner.PlayerCombatState.TurnNumber <= 1)
        {
            Flash();
            await PowerCmd.Apply<VigorPower>(new ThrowingPlayerChoiceContext(), Owner.Creature, DynamicVars["VigorPower"].IntValue, Owner.Creature, null);
        }
    }
}