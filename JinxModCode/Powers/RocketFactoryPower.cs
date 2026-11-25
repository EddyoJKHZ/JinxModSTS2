using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using JinxMod.JinxModCode.Cards;

namespace JinxMod.JinxModCode.Powers;

public class RocketFactoryPower : JinxModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [HoverTipFactory.FromPower<FishbonesPower>(), HoverTipFactory.FromCard<JinxMiniRocket>()];
}

