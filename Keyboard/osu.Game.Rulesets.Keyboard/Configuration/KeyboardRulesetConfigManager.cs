// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Game.Configuration;
using osu.Framework.Localisation;
using osu.Game.Rulesets.Configuration;
using osu.Game.Rulesets.Keyboard.Localisation;
using osu.Game.Rulesets.Keyboard.UI;

namespace osu.Game.Rulesets.Keyboard.Configuration
{
    public enum KeyboardRulesetSetting
    {
        Layout,
        HighlightHomeRow,
        Centring,
        ShowJudgements,
        ShowFollowPoints,
        KeyGap,
        KeyCornerRadius,
        KeyBorderThickness,
        KeyFillColour,
        KeyBorderColour,
        HomeRowFillColour,
        HomeRowBorderColour,
        KeySkins,
        SelectedKeySkin,
        KeyBorderFade,
        UnusedKeyOpacity,
        KeyPressColour,
        KeyLetterColour,
        KeyColours,
        CheckForUpdates,
    }

    /// <summary>Which point of the keyboard sits exactly in the middle of the screen.</summary>
    public enum KeyboardCentring
    {
        [LocalisableDescription(typeof(KeyboardStrings), nameof(KeyboardStrings.CentreWholeKeyboard))]
        WholeKeyboard,

        [LocalisableDescription(typeof(KeyboardStrings), nameof(KeyboardStrings.CentreSpaceBar))]
        SpaceBar,

        // Shown as "between the index fingers": the boundary between G and H is exactly halfway between F and J,
        // and naming it by fingers is right on every layout (on Turkish F those keys say A and K).
        // The member name stays as it is because the saved setting refers to it.
        [LocalisableDescription(typeof(KeyboardStrings), nameof(KeyboardStrings.CentreBetweenIndexFingers))]
        BetweenGAndH,
    }

    /// <summary>Persistent, per-user settings for the keyboard ruleset.</summary>
    public class KeyboardRulesetConfigManager : RulesetConfigManager<KeyboardRulesetSetting>
    {
        public KeyboardRulesetConfigManager(SettingsStore? store, RulesetInfo ruleset, int? variant = null)
            : base(store!, ruleset, variant)
        {
        }

        protected override void InitialiseDefaults()
        {
            base.InitialiseDefaults();

            SetDefault(KeyboardRulesetSetting.Layout, KeyboardLayoutType.EnglishQwerty);
            SetDefault(KeyboardRulesetSetting.HighlightHomeRow, true);
            SetDefault(KeyboardRulesetSetting.Centring, KeyboardCentring.WholeKeyboard);
            SetDefault(KeyboardRulesetSetting.ShowJudgements, true);
            SetDefault(KeyboardRulesetSetting.ShowFollowPoints, true);
            SetDefault(KeyboardRulesetSetting.CheckForUpdates, true);

            var style = KeyStyle.DEFAULT;
            SetDefault(KeyboardRulesetSetting.KeyGap, style.Gap, 0f, 15f, 0.5f);
            SetDefault(KeyboardRulesetSetting.KeyCornerRadius, style.CornerRadius, 0f, 50f, 1f);
            SetDefault(KeyboardRulesetSetting.KeyBorderThickness, style.BorderThickness, 0f, 10f, 0.5f);
            SetDefault(KeyboardRulesetSetting.KeyFillColour, style.Fill.ToHex());
            SetDefault(KeyboardRulesetSetting.KeyBorderColour, style.Border.ToHex());
            SetDefault(KeyboardRulesetSetting.HomeRowFillColour, style.HomeRowFill.ToHex());
            SetDefault(KeyboardRulesetSetting.HomeRowBorderColour, style.HomeRowBorder.ToHex());
            SetDefault(KeyboardRulesetSetting.KeyBorderFade, style.BorderFade, 0f, 100f, 1f);
            SetDefault(KeyboardRulesetSetting.UnusedKeyOpacity, style.UnusedKeyOpacity, 0f, 100f, 1f);
            SetDefault(KeyboardRulesetSetting.KeyPressColour, style.Press.ToHex());
            SetDefault(KeyboardRulesetSetting.KeyLetterColour, style.Letter.ToHex());
            SetDefault(KeyboardRulesetSetting.KeyColours, string.Empty);
            SetDefault(KeyboardRulesetSetting.KeySkins, string.Empty);
            SetDefault(KeyboardRulesetSetting.SelectedKeySkin, "Default");
        }

        /// <summary>
        /// A colour setting as a colour, for colour controls. Changes go both ways: to the stored text and back.
        /// </summary>
        public Bindable<Colour4> GetColourBindable(KeyboardRulesetSetting setting)
        {
            var text = GetBindable<string>(setting);
            var colour = new Bindable<Colour4>(Colour4.FromHex(text.Default)) { Value = GetColour(setting) };

            colour.BindValueChanged(e =>
            {
                string hex = e.NewValue.ToHex();
                if (!string.Equals(text.Value, hex, System.StringComparison.OrdinalIgnoreCase))
                    text.Value = hex;
            });
            text.BindValueChanged(_ => colour.Value = GetColour(setting));

            return colour;
        }

        /// <summary>A colour setting (stored as #RRGGBBAA text), or its default if the stored text is not a colour.</summary>
        public Colour4 GetColour(KeyboardRulesetSetting setting)
        {
            var bindable = GetBindable<string>(setting);

            return Colour4.TryParseHex(bindable.Value, out var colour) ? colour : Colour4.FromHex(bindable.Default);
        }
    }
}
