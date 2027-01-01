using System.Collections.Generic;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using JinxCharacter = JinxMod.JinxModCode.Character.JinxMod;

namespace JinxMod.JinxModCode.Patches;

// The list of Jinx skins and which one is chosen (saved in a small file so it is remembered).
public static class JinxSkins
{
    public sealed record Skin(string Id, string Name);

    // Shown in this order.
    public static readonly Skin[] All =
    {
        new("default",      "Jinx"),
        new("arcane",       "Arcane Jinx"),
        new("cafe_cuties",  "Cafe Cuties Jinx"),
        new("chromacrash",  "Chromacrash Jinx"),
        new("crime_city",   "Crime City Jinx"),
        new("heartseeker",  "Heartseeker Jinx"),
        new("odyssey",      "Odyssey Jinx"),
        new("pool_party",   "Pool Party Jinx"),
        new("project",      "PROJECT: Jinx"),
        new("ruined",       "Ruined Jinx"),
        new("zombie_slayer","Zombie Slayer Jinx"),
    };

    private const string SaveFile = "user://jinx_skin.txt";
    private static string? _current;

    public static string Current
    {
        get
        {
            if (_current != null) return _current;
            _current = "default";
            if (Godot.FileAccess.FileExists(SaveFile))
            {
                string saved = Godot.FileAccess.GetFileAsString(SaveFile).Trim();
                foreach (var s in All) if (s.Id == saved) _current = saved;
            }
            return _current;
        }
    }

    public static void Select(string id)
    {
        _current = id;
        using var f = Godot.FileAccess.Open(SaveFile, Godot.FileAccess.ModeFlags.Write);
        f?.StoreString(id);
        GD.Print($"[JinxMod] Skin selected: {id}");
    }
}

// Adds a "Select Skin" button to the character select screen when Jinx is highlighted.
[HarmonyPatch(typeof(NCharacterSelectScreen), nameof(NCharacterSelectScreen.SelectCharacter))]
public static class JinxSkinButtonPatch
{
    private const string ButtonPath = "InfoPanel/VBoxContainer/JinxSkinButton";

    // Jinx colours (same as the tooltips).
    private static readonly Color JinxPink = new(1.00f, 0.435f, 0.71f);
    private static readonly Color JinxBlue = new(0.435f, 0.80f, 0.95f);
    private static readonly Color Dark     = new(0.09f, 0.07f, 0.14f);
    private static readonly Color CardBg   = new(0.15f, 0.12f, 0.22f);

    public static void Postfix(NCharacterSelectScreen __instance, CharacterModel characterModel)
    {
        var button = __instance.GetNodeOrNull<Button>(ButtonPath);
        if (button == null)
        {
            var parent = __instance.GetNodeOrNull<Control>("InfoPanel/VBoxContainer");
            if (parent == null) return;
            button = new Button { Name = "JinxSkinButton", Text = "Select Skin", CustomMinimumSize = new Vector2(0, 56) };
            StyleButton(button, JinxPink, 26);
            button.Pressed += () => OpenPanel(__instance);
            parent.AddChild(button);
        }
        button.Visible = characterModel is JinxCharacter;
    }

    // ---------- styling helpers ----------
    private static StyleBoxFlat Box(Color bg, Color border, int borderWidth, int radius, Color? glow = null, int glowSize = 0)
    {
        var sb = new StyleBoxFlat { BgColor = bg, BorderColor = border };
        sb.SetBorderWidthAll(borderWidth);
        sb.SetCornerRadiusAll(radius);
        sb.SetContentMarginAll(10f);
        return sb;
    }

    private static void StyleButton(Button b, Color accent, int fontSize)
    {
        var fill = new Color(accent.R * 0.35f, accent.G * 0.35f, accent.B * 0.35f, 1f);
        b.AddThemeStyleboxOverride("normal",        Box(Dark, accent, 2, 14));
        b.AddThemeStyleboxOverride("hover",         Box(fill, accent, 3, 14, new Color(accent, 0.45f), 10));
        b.AddThemeStyleboxOverride("pressed",       Box(accent * 0.55f, accent, 3, 14));
        b.AddThemeStyleboxOverride("hover_pressed", Box(accent * 0.55f, accent, 3, 14));
        b.AddThemeStyleboxOverride("focus",         new StyleBoxEmpty());
        b.AddThemeColorOverride("font_color", Colors.White);
        b.AddThemeColorOverride("font_hover_color", Colors.White);
        b.AddThemeColorOverride("font_pressed_color", Colors.White);
        b.AddThemeFontSizeOverride("font_size", fontSize);
        b.MouseDefaultCursorShape = Control.CursorShape.PointingHand;
    }

    private static void StyleCard(Button b, bool equipped)
    {
        if (equipped)
        {
            var eq = Box(new Color(0.30f, 0.14f, 0.24f), JinxPink, 6, 16);
            b.AddThemeStyleboxOverride("normal", eq);
            b.AddThemeStyleboxOverride("hover", eq);
            b.AddThemeStyleboxOverride("pressed", eq);
            b.AddThemeStyleboxOverride("hover_pressed", eq);
            foreach (var c in new[] { "font_color", "font_hover_color", "font_pressed_color", "font_hover_pressed_color" })
                b.AddThemeColorOverride(c, JinxPink);
        }
        else
        {
            var hover = Box(new Color(0.22f, 0.18f, 0.32f), JinxBlue, 3, 16, new Color(JinxBlue, 0.40f), 10);
            b.AddThemeStyleboxOverride("normal", Box(CardBg, new Color(0.35f, 0.30f, 0.48f), 2, 16));
            b.AddThemeStyleboxOverride("hover", hover);
            b.AddThemeStyleboxOverride("pressed", hover);
            b.AddThemeStyleboxOverride("hover_pressed", hover);
            foreach (var c in new[] { "font_color", "font_hover_color", "font_pressed_color", "font_hover_pressed_color" })
                b.AddThemeColorOverride(c, Colors.White);
        }
        b.AddThemeStyleboxOverride("focus", new StyleBoxEmpty());
        b.AddThemeFontSizeOverride("font_size", 22);
    }

    // ---------- panel ----------
    private static void OpenPanel(NCharacterSelectScreen screen)
    {
        var panel = screen.GetNodeOrNull<Control>("JinxSkinPanel") ?? BuildPanel(screen);
        Refresh(panel);
        panel.Visible = true;
        panel.Modulate = new Color(1f, 1f, 1f, 0f);
        panel.CreateTween().TweenProperty(panel, "modulate:a", 1f, 0.18);
    }

    private static Control BuildPanel(NCharacterSelectScreen screen)
    {
        var root = new Control { Name = "JinxSkinPanel", MouseFilter = Control.MouseFilterEnum.Stop, ZIndex = 50 };
        root.SetAnchorsPreset(Control.LayoutPreset.FullRect);

        var dim = new ColorRect { Color = new Color(0.02f, 0.01f, 0.05f, 0.82f), MouseFilter = Control.MouseFilterEnum.Stop };
        dim.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        root.AddChild(dim);

        var center = new CenterContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        center.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        root.AddChild(center);

        var frame = new PanelContainer { CustomMinimumSize = new Vector2(1080, 740) };
        frame.AddThemeStyleboxOverride("panel", Box(new Color(0.07f, 0.05f, 0.12f, 0.98f), JinxPink, 3, 22, new Color(JinxPink, 0.35f), 24));
        center.AddChild(frame);

        var margin = new MarginContainer();
        foreach (var side in new[] { "margin_left", "margin_right", "margin_top", "margin_bottom" })
            margin.AddThemeConstantOverride(side, 28);
        frame.AddChild(margin);

        var vbox = new VBoxContainer();
        vbox.AddThemeConstantOverride("separation", 14);
        margin.AddChild(vbox);

        var title = new Label { Text = "Select Skin", HorizontalAlignment = HorizontalAlignment.Center };
        title.AddThemeFontSizeOverride("font_size", 42);
        title.AddThemeColorOverride("font_color", JinxPink);
        vbox.AddChild(title);

        var line = new ColorRect { Color = JinxBlue, CustomMinimumSize = new Vector2(0, 3) };
        vbox.AddChild(line);

        var scroll = new ScrollContainer
        {
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
        };
        vbox.AddChild(scroll);

        var gridHolder = new MarginContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        foreach (var side in new[] { "margin_left", "margin_right", "margin_top", "margin_bottom" })
            gridHolder.AddThemeConstantOverride(side, 10);
        scroll.AddChild(gridHolder);

        var grid = new GridContainer { Name = "SkinGrid", Columns = 4, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        grid.AddThemeConstantOverride("h_separation", 20);
        grid.AddThemeConstantOverride("v_separation", 20);
        gridHolder.AddChild(grid);

        foreach (var skin in JinxSkins.All)
        {
            string id = skin.Id;
            var card = new Button
            {
                Name = "skin_" + id,
                Text = skin.Name,
                ExpandIcon = true,
                IconAlignment = HorizontalAlignment.Center,
                VerticalIconAlignment = VerticalAlignment.Top,
                CustomMinimumSize = new Vector2(230, 380),
                MouseDefaultCursorShape = Control.CursorShape.PointingHand,
            };
            string path = $"res://JinxMod/images/skins/{id}.png";
            if (ResourceLoader.Exists(path)) card.Icon = GD.Load<Texture2D>(path);
            card.SetMeta("skin_id", id);
            card.Pressed += () =>
            {
                JinxSkins.Select(id);
                Refresh(root);
                // little pop so you can see it equipped; the window stays open until you press Close
                card.PivotOffset = card.Size / 2f;
                card.Scale = new Vector2(1.06f, 1.06f);
                card.CreateTween().TweenProperty(card, "scale", Vector2.One, 0.22)
                    .SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
            };
            grid.AddChild(card);
        }

        var close = new Button { Text = "Close", CustomMinimumSize = new Vector2(0, 56) };
        StyleButton(close, JinxBlue, 26);
        close.Pressed += () => root.Visible = false;
        vbox.AddChild(close);

        root.Visible = false;
        screen.AddChild(root);
        return root;
    }

    // Marks the equipped skin.
    private static void Refresh(Control root)
    {
        var grid = root.FindChild("SkinGrid", true, false);
        if (grid == null) return;
        foreach (var child in grid.GetChildren())
        {
            if (child is not Button b) continue;
            string id = b.GetMeta("skin_id").AsString();
            string name = id;
            foreach (var s in JinxSkins.All) if (s.Id == id) name = s.Name;
            bool equipped = id == JinxSkins.Current;
            b.Text = equipped ? name + "\nEQUIPPED" : name;
            b.Modulate = equipped ? Colors.White : new Color(0.88f, 0.88f, 0.88f);
            StyleCard(b, equipped);
        }
    }
}