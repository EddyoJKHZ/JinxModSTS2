using BaseLib.Abstracts;
using JinxMod.JinxModCode.Extensions;
using Godot;

namespace JinxMod.JinxModCode.Character;

public class JinxModPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => JinxMod.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}