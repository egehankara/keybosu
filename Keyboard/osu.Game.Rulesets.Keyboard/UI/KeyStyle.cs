// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using osu.Framework.Graphics;
using osu.Game.Rulesets.Keyboard.Configuration;

namespace osu.Game.Rulesets.Keyboard.UI
{
    /// <summary>
    /// How the keys look: the gap between them, their shape, their colours and effects.
    /// Fades and opacities are percentages (0–100). Read from settings when a map starts.
    /// Sizes are in the keyboard's own space, where one key is <see cref="KeyboardPlayfield.KEY_SIZE"/> wide.
    /// </summary>
    public record KeyStyle(
        float Gap,
        float CornerRadius,
        float BorderThickness,
        Colour4 Fill,
        Colour4 Border,
        Colour4 HomeRowFill,
        Colour4 HomeRowBorder,
        float BorderFade = 68,
        Colour4? PressColour = null,
        float UnusedKeyOpacity = 35,
        Colour4? LetterColour = null,
        KeyColourSet? OwnColours = null)
    {
        /// <summary>
        /// The look keybosu! has always had. Colours are written as the #RRGGBBAA text they are saved as,
        /// so a saved default reads back as exactly this.
        /// </summary>
        public static readonly KeyStyle DEFAULT = new KeyStyle(
            Gap: 3,
            CornerRadius: 8,
            BorderThickness: 2,
            Fill: Colour4.FromHex("0000008C"), // black, 55% opaque
            Border: Colour4.FromHex("FFFFFF40"), // white, 25% opaque
            HomeRowFill: Colour4.FromHex("5A5650E6"), // warm light grey, 90% opaque
            HomeRowBorder: Colour4.FromHex("FFFFFF40"),
            BorderFade: 68, // the edge keeps 32% of its colour at the bottom, like light falling on a keycap
            PressColour: Colour4.FromHex("FFFFFFFF"),
            UnusedKeyOpacity: 35,
            LetterColour: Colour4.FromHex("FFFFFFFF"));

        /// <summary>
        /// Empty space on each side of a key, so the gap between two keys is twice this.
        /// Notes, letters and the press highlight use it too, so they always sit exactly on the key.
        /// </summary>
        public float CellPadding => Gap;

        /// <summary>The colour a held key lights up in.</summary>
        public Colour4 Press => PressColour ?? Colour4.White;

        /// <summary>The colour of the letters.</summary>
        public Colour4 Letter => LetterColour ?? Colour4.White;

        public Colour4 FillOf(KeyboardAction? key, bool homeRow) => own(key)?.Fill ?? (homeRow ? HomeRowFill : Fill);

        public Colour4 BorderOf(KeyboardAction? key, bool homeRow) => own(key)?.Border ?? (homeRow ? HomeRowBorder : Border);

        /// <summary>Letters outside the home row are a little fainter, unless the key has a letter colour of its own.</summary>
        public Colour4 LetterOf(KeyboardAction? key, bool homeRow) => own(key)?.Letter ?? Letter.MultiplyAlpha(homeRow ? 1f : 0.8f);

        private KeyColours? own(KeyboardAction? key) => key != null ? OwnColours?.GetValueOrDefault(key.Value) : null;

        public static KeyStyle FromConfig(KeyboardRulesetConfigManager config) => new KeyStyle(
            config.Get<float>(KeyboardRulesetSetting.KeyGap),
            config.Get<float>(KeyboardRulesetSetting.KeyCornerRadius),
            config.Get<float>(KeyboardRulesetSetting.KeyBorderThickness),
            config.GetColour(KeyboardRulesetSetting.KeyFillColour),
            config.GetColour(KeyboardRulesetSetting.KeyBorderColour),
            config.GetColour(KeyboardRulesetSetting.HomeRowFillColour),
            config.GetColour(KeyboardRulesetSetting.HomeRowBorderColour),
            config.Get<float>(KeyboardRulesetSetting.KeyBorderFade),
            config.GetColour(KeyboardRulesetSetting.KeyPressColour),
            config.Get<float>(KeyboardRulesetSetting.UnusedKeyOpacity),
            config.GetColour(KeyboardRulesetSetting.KeyLetterColour),
            KeyColourSet.Parse(config.Get<string>(KeyboardRulesetSetting.KeyColours)));
    }
}
