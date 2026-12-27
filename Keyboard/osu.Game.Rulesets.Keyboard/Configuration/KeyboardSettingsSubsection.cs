// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Game.Graphics;
using osu.Game.Graphics.Containers;
using osu.Game.Graphics.Sprites;
using osu.Framework.Localisation;
using osu.Framework.Platform;
using osu.Framework.Screens;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Keyboard.Localisation;
using osu.Game.Rulesets.Keyboard.Online;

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

        [Resolved]
        private OsuGame? game { get; set; }

        [BackgroundDependencyLoader]
        private void load(GameHost host, OverlayColourProvider colours)
        {
            LinkFlowContainer starNote;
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
                new SettingsItemV2(new KeySkinFormDropdown(config)
                {
                    Caption = KeyboardStrings.KeySkin,
                    HintText = KeyboardStrings.KeySkinTooltip,
                }),
                new SettingsButtonV2
                {
                    Text = KeyboardStrings.OpenKeyLookEditor,
                    TooltipText = KeyboardStrings.OpenKeyLookEditorTooltip,
                    Action = () => game?.PerformFromScreen(screen => screen.Push(new KeyLookEditor(config))),
                },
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
                new SettingsItemV2(new FormCheckBox
                {
                    Caption = KeyboardStrings.CheckForUpdates,
                    HintText = KeyboardStrings.CheckForUpdatesHint,
                    Current = config.GetBindable<bool>(KeyboardRulesetSetting.CheckForUpdates),
                }),
                new SettingsButtonV2
                {
                    Text = KeyboardStrings.ReportBug,
                    TooltipText = KeyboardStrings.ReportBugTooltip,
                    Action = () => openIssue(Feedback.BUG_TEMPLATE),
                },
                new SettingsButtonV2
                {
                    Text = KeyboardStrings.GiveFeedback,
                    TooltipText = KeyboardStrings.GiveFeedbackTooltip,
                    Action = () => openIssue(Feedback.FEEDBACK_TEMPLATE),
                },
                new Container
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Padding = SettingsPanel.CONTENT_PADDING,
                    Child = starNote = new LinkFlowContainer(t => t.Font = OsuFont.Torus.With(size: 14))
                    {
                        RelativeSizeAxes = Axes.X,
                        AutoSizeAxes = Axes.Y,
                        Margin = new MarginPadding { Left = 2, Vertical = 4 },
                    },
                },
                new Container
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Padding = SettingsPanel.CONTENT_PADDING,
                    Child = new OsuSpriteText
                    {
                        Text = $"keybosu! v{KeyboardRuleset.VERSION}",
                        Font = OsuFont.Torus.With(size: 12),
                        Colour = colours.Foreground1,
                        Margin = new MarginPadding { Left = 2, Bottom = 4 },
                    },
                },
            };

            // The ask for a star, with the way to give one: the project's page.
            starNote.AddText(KeyboardStrings.StarNote);
            starNote.NewLine();
            starNote.AddLink(KeyboardStrings.OpenGitHub, () => ExternalOpener.OpenUrl(host, KeyboardRuleset.PROJECT_URL), KeyboardRuleset.PROJECT_URL);

            void openIssue(string template)
                => ExternalOpener.OpenUrl(host, Feedback.NewIssueUrl(template, game?.Version, config.Get<KeyboardLayoutType>(KeyboardRulesetSetting.Layout)));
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
    }
}
