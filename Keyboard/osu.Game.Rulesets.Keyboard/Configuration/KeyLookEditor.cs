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
    /// a title bar on top, the controls on the left and a big live keyboard in the middle.
    /// Every change is kept at once, and leaving saves it into the chosen skin.
    /// </summary>
    public partial class KeyLookEditor : OsuScreen
    {
        public const float SIDEBAR_WIDTH = 360;
        private const float top_bar_height = 50;

        [Cached]
        private readonly OverlayColourProvider colourProvider = new OverlayColourProvider(OverlayColourScheme.Blue);

        private readonly KeyboardRulesetConfigManager config;

        public override bool HideOverlaysOnEnter => true;

        public KeyboardPreview Preview { get; private set; } = null!;

        public KeyLookEditor(KeyboardRulesetConfigManager config)
        {
            this.config = config;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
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
                    },
                },
            },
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
                            header(KeyboardStrings.SectionEffects),
                            group(KeyLookControls.Effects(config)),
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

        public override bool OnExiting(ScreenExitEvent e)
        {
            // Changes are kept as they are made; leaving also stores them in the chosen skin (Default is never changed).
            string skin = config.Get<string>(KeyboardRulesetSetting.SelectedKeySkin);

            if (skin != KeySkins.DEFAULT_NAME)
                new KeySkins(config).SaveCurrent(skin);

            return base.OnExiting(e);
        }
    }
}
