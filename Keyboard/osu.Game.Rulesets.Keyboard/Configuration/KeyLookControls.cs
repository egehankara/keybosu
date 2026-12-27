// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Linq;
using osu.Framework.Bindables;
using osu.Framework.Extensions.IEnumerableExtensions;
using osu.Framework.Graphics;
using osu.Framework.Localisation;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Keyboard.Localisation;
using osu.Game.Rulesets.Keyboard.UI;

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
            slider(config, KeyboardRulesetSetting.KeyBorderFade, KeyboardStrings.KeyBorderFade, KeyboardStrings.KeyBorderFadeTooltip),
        };

        public static Drawable[] Colours(KeyboardRulesetConfigManager config) => new Drawable[]
        {
            colour(config, config.GetColourBindable(KeyboardRulesetSetting.KeyFillColour), KeyboardStrings.KeyFillColour),
            colour(config, config.GetColourBindable(KeyboardRulesetSetting.KeyBorderColour), KeyboardStrings.KeyBorderColour),
            colour(config, config.GetColourBindable(KeyboardRulesetSetting.KeyLetterColour), KeyboardStrings.KeyLetterColour),
            colour(config, config.GetColourBindable(KeyboardRulesetSetting.KeyPressColour), KeyboardStrings.KeyPressColour, KeyboardStrings.KeyPressColourTooltip),
        };

        public static Drawable[] HomeRow(KeyboardRulesetConfigManager config) => new Drawable[]
        {
            new SettingsItemV2(new FormCheckBox
            {
                Caption = KeyboardStrings.HighlightHomeRow,
                HintText = KeyboardStrings.HighlightHomeRowTooltip,
                Current = config.GetBindable<bool>(KeyboardRulesetSetting.HighlightHomeRow),
            }),
            colour(config, config.GetColourBindable(KeyboardRulesetSetting.HomeRowFillColour), KeyboardStrings.HomeRowFillColour, KeyboardStrings.HomeRowColourTooltip),
            colour(config, config.GetColourBindable(KeyboardRulesetSetting.HomeRowBorderColour), KeyboardStrings.HomeRowBorderColour, KeyboardStrings.HomeRowColourTooltip),
        };

        public static Drawable[] UnusedKeys(KeyboardRulesetConfigManager config) => new Drawable[]
        {
            slider(config, KeyboardRulesetSetting.UnusedKeyOpacity, KeyboardStrings.UnusedKeyOpacity, KeyboardStrings.UnusedKeyOpacityTooltip),
        };

        /// <summary>The colours of one key. Reverting one makes it follow the other keys again.</summary>
        public static Drawable[] OneKey(KeyboardRulesetConfigManager config, KeyboardAction key)
        {
            bool homeRow = config.Get<bool>(KeyboardRulesetSetting.HighlightHomeRow) && KeyboardLayout.HOME_ROW.Contains(key);

            return new Drawable[]
            {
                colour(config, own(s => s.FillOf(key, homeRow), (c, v) => c with { Fill = v }), KeyboardStrings.KeyFillColour),
                colour(config, own(s => s.BorderOf(key, homeRow), (c, v) => c with { Border = v }), KeyboardStrings.KeyBorderColour),
                colour(config, own(s => s.LetterOf(key, homeRow), (c, v) => c with { Letter = v }), KeyboardStrings.KeyLetterColour),
            };

            Bindable<Colour4> own(Func<KeyStyle, Colour4> read, Func<KeyColours, Colour4?, KeyColours> write)
            {
                var style = KeyStyle.FromConfig(config);
                var shared = read(style with { OwnColours = null });
                var bindable = new Bindable<Colour4>(shared) { Value = read(style) };

                bindable.BindValueChanged(e =>
                {
                    var set = KeyColourSet.Parse(config.Get<string>(KeyboardRulesetSetting.KeyColours)) ?? new KeyColourSet();
                    var colours = write(set.GetValueOrDefault(key) ?? new KeyColours(), e.NewValue == shared ? null : e.NewValue);

                    if (colours == new KeyColours())
                        set.Remove(key);
                    else
                        set[key] = colours;

                    config.SetValue(KeyboardRulesetSetting.KeyColours, KeyColourSet.ToText(set));
                });

                return bindable;
            }
        }

        private static SettingsItemV2 slider(KeyboardRulesetConfigManager config, KeyboardRulesetSetting setting, LocalisableString caption, LocalisableString hint)
            => new SettingsItemV2(new FormSliderBar<float>
            {
                Caption = caption,
                HintText = hint,
                Current = config.GetBindable<float>(setting),
            });

        private static SettingsItemV2 colour(KeyboardRulesetConfigManager config, Bindable<Colour4> current, LocalisableString caption, LocalisableString hint = default)
        {
            var control = new FormColour
            {
                Caption = caption,
                HintText = hint,
                Current = current,
            };

            // The palette offers the skin's own colours, so matching colours are one click away.
            var style = KeyStyle.FromConfig(config);
            control.Suggestions.AddRange(new[] { style.Fill, style.Border, style.HomeRowFill, style.HomeRowBorder, style.Letter, style.Press }.Select(c => c.Opacity(1f)).Distinct());

            return new SettingsItemV2(control);
        }
    }
}
