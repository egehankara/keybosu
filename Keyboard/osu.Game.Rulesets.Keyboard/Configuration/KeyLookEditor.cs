// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Cursor;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Localisation;
using osu.Framework.Screens;
using osu.Game.Graphics;
using osu.Game.Graphics.Containers;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterface;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Keyboard.Localisation;
using osu.Game.Rulesets.Keyboard.UI;
using osu.Game.Screens;
using osuTK;

namespace osu.Game.Rulesets.Keyboard.Configuration
{
    /// <summary>
    /// A full screen for changing the look of the keys, laid out like osu!'s skin layout editor:
    /// a bar with the actions on top, the controls on the left and a big live keyboard in the middle.
    /// Leaving without saving puts back the look (and chosen skin) the player had when they opened it.
    /// </summary>
    public partial class KeyLookEditor : OsuScreen
    {
        public const float SIDEBAR_WIDTH = 360;
        private const float top_bar_height = 50;

        [Cached]
        private readonly OverlayColourProvider colourProvider = new OverlayColourProvider(OverlayColourScheme.Blue);

        private readonly KeyboardRulesetConfigManager config;

        public override bool HideOverlaysOnEnter => true;

        public KeySkinSettings SkinSettings { get; private set; } = null!;

        public KeyboardPreview Preview { get; private set; } = null!;

        public RoundedButton SaveButton { get; private set; } = null!;

        public RoundedButton ResetButton { get; private set; } = null!;

        /// <summary>Whether the look differs from the one last saved (or the one there was when the editor opened).</summary>
        public bool HasUnsavedChanges => KeyStyle.FromConfig(config) != savedStyle || selected.Value != savedSkin;

        private KeyStyle savedStyle = KeyStyle.DEFAULT;
        private string savedSkin = KeySkins.DEFAULT_NAME;
        private Bindable<string> selected = null!;
        private OsuSpriteText status = null!;

        public KeyLookEditor(KeyboardRulesetConfigManager config)
        {
            this.config = config;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            selected = config.GetBindable<string>(KeyboardRulesetSetting.SelectedKeySkin);
            remember();

            InternalChild = new PopoverContainer
            {
                RelativeSizeAxes = Axes.Both,
                Children = new Drawable[]
                {
                    new Box
                    {
                        RelativeSizeAxes = Axes.Both,
                        Colour = colourProvider.Background6,
                    },
                    topBar(),
                    new Container
                    {
                        RelativeSizeAxes = Axes.Both,
                        Padding = new MarginPadding { Top = top_bar_height },
                        Children = new Drawable[]
                        {
                            sidebar(),
                            new Container
                            {
                                RelativeSizeAxes = Axes.Both,
                                Padding = new MarginPadding { Left = SIDEBAR_WIDTH + 40, Right = 40, Vertical = 40 },
                                Child = Preview = new KeyboardPreview(config)
                                {
                                    Anchor = Anchor.Centre,
                                    Origin = Anchor.Centre,
                                },
                            },
                        },
                    },
                },
            };
        }

        private Drawable topBar() => new Container
        {
            RelativeSizeAxes = Axes.X,
            Height = top_bar_height,
            Children = new Drawable[]
            {
                new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = colourProvider.Background4,
                },
                new FillFlowContainer
                {
                    Anchor = Anchor.CentreLeft,
                    Origin = Anchor.CentreLeft,
                    AutoSizeAxes = Axes.Both,
                    Direction = FillDirection.Horizontal,
                    Spacing = new Vector2(15, 0),
                    Margin = new MarginPadding { Left = 20 },
                    Children = new Drawable[]
                    {
                        new OsuSpriteText
                        {
                            Anchor = Anchor.CentreLeft,
                            Origin = Anchor.CentreLeft,
                            Text = KeyboardStrings.KeyLookEditor,
                            Font = OsuFont.Torus.With(size: 20, weight: FontWeight.Bold),
                        },
                        status = new OsuSpriteText
                        {
                            Anchor = Anchor.CentreLeft,
                            Origin = Anchor.CentreLeft,
                            Font = OsuFont.Torus.With(size: 16),
                            Colour = colourProvider.Content2,
                        },
                    },
                },
                new FillFlowContainer
                {
                    Anchor = Anchor.CentreRight,
                    Origin = Anchor.CentreRight,
                    AutoSizeAxes = Axes.Both,
                    Direction = FillDirection.Horizontal,
                    Spacing = new Vector2(10, 0),
                    Margin = new MarginPadding { Right = 15 },
                    Children = new Drawable[]
                    {
                        ResetButton = button(KeyboardStrings.ResetKeyLook, reset),
                        SaveButton = button(KeyboardStrings.SaveKeyLook, save),
                    },
                },
            },
        };

        private static RoundedButton button(LocalisableString text, System.Action action) => new RoundedButton
        {
            Anchor = Anchor.CentreRight,
            Origin = Anchor.CentreRight,
            Width = 140,
            Text = text,
            Action = action,
        };

        private Drawable sidebar() => new Container
        {
            RelativeSizeAxes = Axes.Y,
            Width = SIDEBAR_WIDTH,
            Children = new Drawable[]
            {
                new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = colourProvider.Background5,
                },
                new OsuScrollContainer
                {
                    RelativeSizeAxes = Axes.Both,
                    Child = new FillFlowContainer
                    {
                        RelativeSizeAxes = Axes.X,
                        AutoSizeAxes = Axes.Y,
                        Direction = FillDirection.Vertical,
                        Spacing = new Vector2(0, 5),
                        Padding = new MarginPadding { Horizontal = 10, Bottom = 20 },
                        Children = new Drawable[]
                        {
                            header(KeyboardStrings.SectionSkins),
                            SkinSettings = new KeySkinSettings(config),
                            header(KeyboardStrings.SectionShape),
                            group(KeyLookControls.Shape(config)),
                            header(KeyboardStrings.SectionColours),
                            new SettingsItemV2(new FormCheckBox
                            {
                                Caption = KeyboardStrings.HighlightHomeRow,
                                HintText = KeyboardStrings.HighlightHomeRowTooltip,
                                Current = config.GetBindable<bool>(KeyboardRulesetSetting.HighlightHomeRow),
                            }),
                            group(KeyLookControls.Colours(config)),
                        },
                    },
                },
            },
        };

        private static Drawable group(Drawable[] children) => new FillFlowContainer
        {
            RelativeSizeAxes = Axes.X,
            AutoSizeAxes = Axes.Y,
            Direction = FillDirection.Vertical,
            Spacing = new Vector2(0, 5),
            Children = children,
        };

        private static Drawable header(LocalisableString text) => new OsuSpriteText
        {
            Text = text,
            Font = OsuFont.Torus.With(size: 18, weight: FontWeight.Bold),
            Margin = new MarginPadding { Left = 2, Top = 15, Bottom = 2 },
        };

        protected override void Update()
        {
            base.Update();
            status.Text = HasUnsavedChanges ? KeyboardStrings.UnsavedChanges : default;
        }

        private void remember()
        {
            savedStyle = KeyStyle.FromConfig(config);
            savedSkin = selected.Value;
        }

        /// <summary>Keeps the current look. If a saved skin is chosen, the skin is updated too.</summary>
        private void save()
        {
            if (selected.Value != KeySkins.DEFAULT_NAME)
                SkinSettings.Skins.SaveCurrent(selected.Value);

            remember();
        }

        private void reset()
        {
            if (selected.Value != KeySkins.DEFAULT_NAME)
                selected.Value = KeySkins.DEFAULT_NAME;
            else
                SkinSettings.Skins.Apply(KeyStyle.DEFAULT);
        }

        public override bool OnExiting(ScreenExitEvent e)
        {
            if (HasUnsavedChanges)
            {
                // Choosing the skin first applies its look; the look the player had then goes over it.
                selected.Value = savedSkin;
                SkinSettings.Skins.Apply(savedStyle);
            }

            return base.OnExiting(e);
        }
    }
}
