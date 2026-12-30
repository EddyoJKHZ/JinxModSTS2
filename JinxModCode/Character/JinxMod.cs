using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using JinxMod.JinxModCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using JinxMod.JinxModCode.Cards;
using JinxMod.JinxModCode.Relics;

namespace JinxMod.JinxModCode.Character;

public class JinxMod : PlaceholderCharacterModel
{
    public const string CharacterId = "JinxMod";
    
    public static readonly Color Color = new("ffffff");

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 70;
    
    public override IEnumerable<CardModel> StartingDeck => [
        ModelDb.Card<JinxStrike>(),
        ModelDb.Card<JinxStrike>(),
        ModelDb.Card<JinxStrike>(),
        ModelDb.Card<JinxStrike>(),
        ModelDb.Card<JinxZap>(),
        ModelDb.Card<JinxDefend>(),
        ModelDb.Card<JinxDefend>(),
        ModelDb.Card<JinxDefend>(),
        ModelDb.Card<JinxDefend>(),
        ModelDb.Card<JinxSwitcheroo>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<TrustyGuns>()
    ];
    
    public override CardPoolModel CardPool => ModelDb.CardPool<JinxModCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<JinxModRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<JinxModPotionPool>();
    
    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets. 
        These are just some of the simplest assets, given some placeholders to differentiate your character with. 
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }
    public override string CustomIconTexturePath => "jinx_icon.png".CharacterUiPath();
    public override string CustomIconOutlineTexturePath => "jinx_icon_outline.png".CharacterUiPath();    
    public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectBg => "res://scenes/screens/char_select/char_select_bg_jinxmod-jinx_mod.tscn";
    public override string CustomVisualPath => "res://JinxMod/scenes/jinx_visuals.tscn";
    public override BaseLib.Abstracts.CustomEnergyCounter? CustomEnergyCounter =>
        new BaseLib.Abstracts.CustomEnergyCounter(
            layer => $"res://JinxMod/images/energy/jinx_energy_layer{layer}.png",
            new Godot.Color(0.05f, 0.20f, 0.35f),   // outline around the number
            new Godot.Color(0.30f, 0.80f, 1.00f));  // burst colour

    public override string? CustomEnergyCounterPath => null;
    public override string CustomArmPointingTexturePath => "jinx_arm_pointing.png".CharacterUiPath();
    public override string CustomArmRockTexturePath => "jinx_arm_rock.png".CharacterUiPath();
    public override string CustomArmPaperTexturePath => "jinx_arm_paper.png".CharacterUiPath();
    public override string CustomArmScissorsTexturePath => "jinx_arm_scissors.png".CharacterUiPath();
    public override string CharacterSelectSfx => "event:/sfx/characters/defect/defect_lightning_evoke";
    public override string? CustomMerchantAnimPath => "res://JinxMod/scenes/jinx_merchant.tscn";
}