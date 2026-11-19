using JinxMod.JinxModCode.Relics;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace JinxMod.JinxModCode.Powers;

public class FishbonesPower : JinxModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        var relic = Owner.Player?.GetRelic<TrustyGuns>();
        if (relic != null)
        {
            relic.FishbonesEquipped = true;
        }
        JinxMod.JinxModCode.Patches.JinxWeaponLook.Refresh(Owner);
        return Task.CompletedTask;
    }
}