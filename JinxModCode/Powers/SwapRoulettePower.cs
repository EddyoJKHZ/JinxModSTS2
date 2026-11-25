using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace JinxMod.JinxModCode.Powers;

public class SwapRoulettePower : JinxModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // Effect sizes by level (the power's amount): level 1 = 3 / 4 / 1 / 3, level 2 = 5 / 6 / 2 / 5.
    public static decimal DamageFor(int level) => 1 + 2 * level;
    public static decimal BlockFor(int level) => 2 + 2 * level;
    public static decimal CardsFor(int level) => level;
    public static decimal VigorFor(int level) => 1 + 2 * level;

    // Called from Weapons.Swap every time Jinx swaps guns.
    public async Task Spin(PlayerChoiceContext choiceContext)
    {
        Flash();
        var rng = Owner.Player!.RunState.Rng.CombatTargets;
        var options = new List<int> { 0, 1, 2, 3 };
        var pick = rng.NextItem(options);

        if (pick == 0)
        {
            var enemies = Owner.CombatState!.HittableEnemies;
            if (enemies.Count > 0)
            {
                var target = rng.NextItem(enemies);
                await CreatureCmd.Damage(choiceContext, target, DamageFor(Amount), ValueProp.Unpowered, Owner);
            }
        }
        else if (pick == 1)
        {
            await CreatureCmd.GainBlock(Owner, new BlockVar(BlockFor(Amount), ValueProp.Unpowered), null);
        }
        else if (pick == 2)
        {
            await CardPileCmd.Draw(choiceContext, CardsFor(Amount), Owner.Player!);
        }
        else
        {
            await PowerCmd.Apply<VigorPower>(choiceContext, Owner, VigorFor(Amount), Owner, null);
        }
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [HoverTipFactory.Static(StaticHoverTip.Block), HoverTipFactory.FromPower<VigorPower>()];
}