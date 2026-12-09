// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using System.Linq;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Framework.Localisation;
using osu.Framework.Platform;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Keyboard.Localisation;

namespace osu.Game.Rulesets.Keyboard.Configuration
{
    /// <summary>
    /// The "Keyboard" section shown under Settings > Ruleset. Built the same way as osu!'s own ruleset settings
    /// (SettingsItemV2 around Form controls), so it gets the current settings look: rounded rows, toggle switches,
    /// a "?" hint and a revert-to-default button.
    /// </summary>
    public partial class KeyboardSettingsSubsection : RulesetSettingsSubsection
    {
        public KeyboardSettingsSubsection(KeyboardRuleset ruleset)
            : base(ruleset)
        {
        }

        [BackgroundDependencyLoader]
        private void load(GameHost host)
        {
            var config = (KeyboardRulesetConfigManager)Config;

            Children = new Drawable[]
            {
                header(KeyboardStrings.SectionKeyboard),
                new SettingsItemV2(new FormEnumDropdown<KeyboardLayoutType>
                {
                    Items = KeyboardLayout.BY_POPULARITY,
                    Caption = KeyboardStrings.KeyboardLayout,
                    HintText = KeyboardStrings.KeyboardLayoutTooltip,
                    Current = config.GetBindable<KeyboardLayoutType>(KeyboardRulesetSetting.Layout),
                }),
                new SettingsItemV2(new FormEnumDropdown<KeyboardType>
                {
                    Caption = KeyboardStrings.KeyboardType,
                    HintText = KeyboardStrings.KeyboardTypeTooltip,
                    Current = config.GetBindable<KeyboardType>(KeyboardRulesetSetting.KeyboardType),
                }),
                new SettingsItemV2(new FormEnumDropdown<KeyboardCentring>
                {
                    Caption = KeyboardStrings.ScreenCentre,
                    HintText = KeyboardStrings.ScreenCentreTooltip,
                    Current = config.GetBindable<KeyboardCentring>(KeyboardRulesetSetting.Centring),
                }),
                new SettingsItemV2(new FormCheckBox
                {
                    Caption = KeyboardStrings.HighlightHomeRow,
                    HintText = KeyboardStrings.HighlightHomeRowTooltip,
                    Current = config.GetBindable<bool>(KeyboardRulesetSetting.HighlightHomeRow),
                }),
                header(KeyboardStrings.SectionKeyLook),
                new KeyboardPreview(config),
                new SettingsItemV2(new FormSliderBar<float>
                {
                    Caption = KeyboardStrings.KeyGap,
                    HintText = KeyboardStrings.KeyGapTooltip,
                    Current = config.GetBindable<float>(KeyboardRulesetSetting.KeyGap),
                }),
                new SettingsItemV2(new FormSliderBar<float>
                {
                    Caption = KeyboardStrings.KeyCornerRadius,
                    HintText = KeyboardStrings.KeyCornerRadiusTooltip,
                    Current = config.GetBindable<float>(KeyboardRulesetSetting.KeyCornerRadius),
                }),
                new SettingsItemV2(new FormSliderBar<float>
                {
                    Caption = KeyboardStrings.KeyBorderThickness,
                    HintText = KeyboardStrings.KeyBorderThicknessTooltip,
                    Current = config.GetBindable<float>(KeyboardRulesetSetting.KeyBorderThickness),
                }),
                colour(config, KeyboardRulesetSetting.KeyFillColour, KeyboardStrings.KeyFillColour),
                colour(config, KeyboardRulesetSetting.KeyBorderColour, KeyboardStrings.KeyBorderColour),
                colour(config, KeyboardRulesetSetting.HomeRowFillColour, KeyboardStrings.HomeRowFillColour, KeyboardStrings.HomeRowColourTooltip),
                colour(config, KeyboardRulesetSetting.HomeRowBorderColour, KeyboardStrings.HomeRowBorderColour, KeyboardStrings.HomeRowColourTooltip),
                new KeySkinSettings(config),
                header(KeyboardStrings.SectionGameplay),
                new SettingsItemV2(new FormCheckBox
                {
                    Caption = KeyboardStrings.ShowJudgements,
                    HintText = KeyboardStrings.ShowJudgementsTooltip,
                    Current = config.GetBindable<bool>(KeyboardRulesetSetting.ShowJudgements),
                }),
                new SettingsItemV2(new FormCheckBox
                {
                    Caption = KeyboardStrings.ShowFollowPoints,
                    HintText = KeyboardStrings.ShowFollowPointsTooltip,
                    Current = config.GetBindable<bool>(KeyboardRulesetSetting.ShowFollowPoints),
                }),
                header(KeyboardStrings.SectionSupport),
                new SettingsButtonV2
                {
                    Text = KeyboardStrings.Feedback,
                    Action = () => host.OpenUrlExternally(KeyboardRuleset.PROJECT_URL),
                },
            };
        }

        /// <summary>A category title between groups of settings.</summary>
        private static Drawable header(LocalisableString text) => new Container
        {
            RelativeSizeAxes = Axes.X,
            AutoSizeAxes = Axes.Y,
            Padding = SettingsPanel.CONTENT_PADDING,
            Child = new OsuSpriteText
            {
                Text = text,
                Font = OsuFont.Torus.With(size: 18, weight: FontWeight.Bold),
                Margin = new MarginPadding { Left = 2, Top = 12, Bottom = 2 },
            },
        };

        /// <summary>The key colours, offered in every colour picker's palette so matching colours are one click away.</summary>
        private static readonly KeyboardRulesetSetting[] key_colours =
        {
            KeyboardRulesetSetting.KeyFillColour,
            KeyboardRulesetSetting.KeyBorderColour,
            KeyboardRulesetSetting.HomeRowFillColour,
            KeyboardRulesetSetting.HomeRowBorderColour,
        };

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
