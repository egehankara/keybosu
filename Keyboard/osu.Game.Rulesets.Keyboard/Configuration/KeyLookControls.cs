// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using osu.Framework.Graphics;
using osu.Framework.Localisation;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Keyboard.Localisation;

namespace osu.Game.Rulesets.Keyboard.Configuration
{
    /// <summary>The controls that change the look of the keys, as shown in the key look editor.</summary>
    public static class KeyLookControls
    {
        public static Drawable[] Shape(KeyboardRulesetConfigManager config) => new Drawable[]
        {
            slider(config, KeyboardRulesetSetting.KeyGap, KeyboardStrings.KeyGap, KeyboardStrings.KeyGapTooltip),
            slider(config, KeyboardRulesetSetting.KeyCornerRadius, KeyboardStrings.KeyCornerRadius, KeyboardStrings.KeyCornerRadiusTooltip),
            slider(config, KeyboardRulesetSetting.KeyBorderThickness, KeyboardStrings.KeyBorderThickness, KeyboardStrings.KeyBorderThicknessTooltip),
        };

        public static Drawable[] Colours(KeyboardRulesetConfigManager config) => new Drawable[]
        {
            colour(config, KeyboardRulesetSetting.KeyFillColour, KeyboardStrings.KeyFillColour),
            colour(config, KeyboardRulesetSetting.KeyBorderColour, KeyboardStrings.KeyBorderColour),
            colour(config, KeyboardRulesetSetting.HomeRowFillColour, KeyboardStrings.HomeRowFillColour, KeyboardStrings.HomeRowColourTooltip),
            colour(config, KeyboardRulesetSetting.HomeRowBorderColour, KeyboardStrings.HomeRowBorderColour, KeyboardStrings.HomeRowColourTooltip),
            colour(config, KeyboardRulesetSetting.KeyPressColour, KeyboardStrings.KeyPressColour, KeyboardStrings.KeyPressColourTooltip),
        };

        public static Drawable[] Effects(KeyboardRulesetConfigManager config) => new Drawable[]
        {
            slider(config, KeyboardRulesetSetting.KeyBorderFade, KeyboardStrings.KeyBorderFade, KeyboardStrings.KeyBorderFadeTooltip),
            slider(config, KeyboardRulesetSetting.UnusedKeyOpacity, KeyboardStrings.UnusedKeyOpacity, KeyboardStrings.UnusedKeyOpacityTooltip),
        };

        /// <summary>The key colours, offered in every colour picker's palette so matching colours are one click away.</summary>
        private static readonly KeyboardRulesetSetting[] key_colours =
        {
            KeyboardRulesetSetting.KeyFillColour,
            KeyboardRulesetSetting.KeyBorderColour,
            KeyboardRulesetSetting.HomeRowFillColour,
            KeyboardRulesetSetting.HomeRowBorderColour,
            KeyboardRulesetSetting.KeyPressColour,
        };

        private static SettingsItemV2 slider(KeyboardRulesetConfigManager config, KeyboardRulesetSetting setting, LocalisableString caption, LocalisableString hint)
            => new SettingsItemV2(new FormSliderBar<float>
            {
                Caption = caption,
                HintText = hint,
                Current = config.GetBindable<float>(setting),
            });

        private static SettingsItemV2 colour(KeyboardRulesetConfigManager config, KeyboardRulesetSetting setting, LocalisableString caption,
                                             LocalisableString hint = default)
        {
            var control = new FormColour
            {
                Caption = caption,
                HintText = hint,
                Current = config.GetColourBindable(setting),
            };

            control.Suggestions.AddRange(key_colours.Select(c => config.GetColour(c).Opacity(1)).Distinct());

            return new SettingsItemV2(control);
        }
    }
}
