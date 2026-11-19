using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using JinxMod.JinxModCode.Character;
using JinxMod.JinxModCode.Extensions;

namespace JinxMod.JinxModCode.Potions;

[Pool(typeof(JinxModPotionPool))]
public abstract class JinxModPotion : CustomPotionModel
{
	public override string? CustomPackedImagePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();
	public override string? CustomPackedOutlinePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}