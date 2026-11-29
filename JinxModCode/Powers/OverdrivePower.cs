using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace JinxMod.JinxModCode.Powers;

// Amount = how many swaps it takes. Every time that many swaps happen, gain 1 Strength.
public class OverdrivePower : JinxModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    private int _swaps;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];

    // Called from Weapons.Swap every time Jinx swaps guns.
    public async Task OnSwap(PlayerChoiceContext choiceContext)
    {
        _swaps++;
        if (_swaps >= Amount)
        {
            _swaps = 0;
            Flash();
            await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, 1m, Owner, null);
        }
    }
}