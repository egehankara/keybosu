// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Extensions;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Cursor;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.UserInterface;
using osu.Framework.Input.Events;
using osu.Framework.Localisation;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Rulesets.Keyboard.Localisation;
using osu.Game.Skinning;
using osuTK.Graphics;
using osuTK;

namespace osu.Game.Rulesets.Keyboard.Configuration
{
    /// <summary>
    /// One colour setting in osu!'s current settings style: a caption with a swatch of the colour on the right.
    /// Clicking it opens osu!'s colour picker (hue, saturation, hex and a palette) in a popover to the left of the row,
    /// so the rows below don't move. Clicking outside closes it.
    /// Below the picker an opacity slider sets how see-through the colour is.
    /// The palette also offers the current osu! skin's combo colours.
    /// </summary>
    public partial class FormColour : CompositeDrawable, IFormControl, IHasCurrentValue<Colour4>, IHasPopover
    {
        public LocalisableString Caption { get; init; }

        public LocalisableString HintText { get; init; }

        /// <summary>Colours offered in the picker's palette, for example the other key colours.</summary>
        public BindableList<Colour4> Suggestions { get; } = new BindableList<Colour4>();

        private readonly BindableWithCurrent<Colour4> current = new BindableWithCurrent<Colour4>();

        public Bindable<Colour4> Current
        {
            get => current.Current;
            set => current.Current = value;
        }

        public event Action? ValueChanged;

        public bool IsDefault => Current.IsDefault;

        public void SetDefault() => Current.SetDefault();

        public bool IsDisabled => Current.Disabled;

        public float MainDrawHeight => header.DrawHeight;

        public IEnumerable<LocalisableString> FilterTerms => new[] { Caption, HintText };

        /// <summary>Whether the colour picker is open.</summary>
        public bool Expanded => popover?.State.Value == Visibility.Visible;

        private const float swatch_size = 30;

        private Container header = null!;
        private Box swatch = null!;
        private OsuSpriteText hexText = null!;
        private ColourPopover? popover;
        private FormControlBackground background = null!;

        public FormColour()
        {
            RelativeSizeAxes = Axes.X;
            AutoSizeAxes = Axes.Y;
        }

        [BackgroundDependencyLoader]
        private void load(ISkinSource? skin)
        {
            var combo = skin?.GetConfig<GlobalSkinColours, IReadOnlyList<Color4>>(GlobalSkinColours.ComboColours)?.Value;
            if (combo != null)
            {
                foreach (var c in combo)
                {
                    var colour = ((Colour4)c).Opacity(1f);
                    if (!Suggestions.Contains(colour))
                        Suggestions.Add(colour);
                }
            }

            InternalChildren = new Drawable[]
            {
                background = new FormControlBackground(),
                new Container
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Padding = new MarginPadding(9),
                    Child = header = new Container
                        {
                            RelativeSizeAxes = Axes.X,
                            Height = swatch_size,
                            Children = new Drawable[]
                            {
                                new Container
                                {
                                    Anchor = Anchor.CentreLeft,
                                    Origin = Anchor.CentreLeft,
                                    RelativeSizeAxes = Axes.X,
                                    AutoSizeAxes = Axes.Y,
                                    // Long captions wrap before the swatch and the colour's code.
                                    Padding = new MarginPadding { Right = 125 },
                                    Child = new FormFieldCaption
                                    {
                                        Caption = Caption,
                                        TooltipText = HintText,
                                    },
                                },
                                new FillFlowContainer
                                {
                                    Anchor = Anchor.CentreRight,
                                    Origin = Anchor.CentreRight,
                                    AutoSizeAxes = Axes.Both,
                                    Direction = FillDirection.Horizontal,
                                    Spacing = new Vector2(8, 0),
                                    Children = new Drawable[]
                                    {
                                        hexText = new OsuSpriteText
                                        {
                                            Anchor = Anchor.CentreRight,
                                            Origin = Anchor.CentreRight,
                                            // Fixed-width digits, so every colour's code is equally wide and the rows line up.
                                            Font = OsuFont.Style.Body.With(fixedWidth: true),
                                        },
                                        new Container
                                        {
                                            Anchor = Anchor.CentreRight,
                                            Origin = Anchor.CentreRight,
                                            Size = new Vector2(swatch_size),
                                            Masking = true,
                                            CornerRadius = 5,
                                            BorderThickness = 2,
                                            BorderColour = Colour4.White.Opacity(0.5f),
                                            Children = new Drawable[]
                                            {
                                                // A checkerboard-ish dark backing, so see-through colours still show as see-through.
                                                new Box { RelativeSizeAxes = Axes.Both, Colour = Colour4.Gray },
                                                swatch = new Box { RelativeSizeAxes = Axes.Both },
                                            },
                                        },
                                    },
                                },
                            },
                        },
                },
            };
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();


            Current.BindValueChanged(e =>
            {
                swatch.Colour = e.NewValue;
                hexText.Text = e.NewValue.ToHex();

                ValueChanged?.Invoke();
            }, true);

            Current.BindDisabledChanged(disabled => background.VisualStyle = disabled ? VisualStyle.Disabled : VisualStyle.Normal, true);
        }

        protected override bool OnClick(ClickEvent e)
        {
            if (Current.Disabled)
                return false;

            this.ShowPopover();
            return true;
        }

        protected override bool OnHover(HoverEvent e)
        {
            if (!Current.Disabled)
                background.VisualStyle = VisualStyle.Hovered;
            return base.OnHover(e);
        }

        protected override void OnHoverLost(HoverLostEvent e)
        {
            background.VisualStyle = Current.Disabled ? VisualStyle.Disabled : VisualStyle.Normal;
            base.OnHoverLost(e);
        }

        public Popover GetPopover() => popover = new ColourPopover(this);

        private partial class ColourPopover : OsuPopover
        {
            public FormSliderBar<float> OpacitySlider { get; }

            public ColourPopover(FormColour owner)
                : base(false)
            {
                // To the left of the row: the editor's panel sits on the right of the screen, so there is room there.
                AllowableAnchors = new[] { Anchor.CentreLeft, Anchor.TopLeft, Anchor.BottomLeft };

                OsuColourPicker picker;
                var opacity = new BindableFloat(MathF.Round(owner.Current.Value.A * 100)) { MinValue = 0, MaxValue = 100, Precision = 1 };
                Child = new FillFlowContainer
                {
                    AutoSizeAxes = Axes.Both,
                    Direction = FillDirection.Vertical,
                    Spacing = new Vector2(0, 8),
                    Children = new Drawable[]
                    {
                        picker = new OsuColourPicker { Current = { Value = owner.Current.Value.Opacity(1f) } },
                        // The slider is as wide as what holds it.
                        new Container
                        {
                            Width = 300,
                            AutoSizeAxes = Axes.Y,
                            Child = OpacitySlider = new FormSliderBar<float>
                            {
                                Caption = KeyboardStrings.ColourOpacity,
                                Current = opacity,
                            },
                        },
                    },
                };
                opacity.BindValueChanged(e =>
                {
                    var withOpacity = owner.Current.Value.Opacity(e.NewValue / 100);
                    if (!owner.Current.Disabled && owner.Current.Value != withOpacity)
                        owner.Current.Value = withOpacity;
                });
                picker.Suggestions.BindTo(owner.Suggestions);

                picker.Current.BindValueChanged(e =>
                {
                    // The picker only knows opaque colours: the opacity comes from the slider.
                    var withOpacity = e.NewValue.Opacity(owner.Current.Value.A);
                    if (!owner.Current.Disabled && owner.Current.Value != withOpacity)
                        owner.Current.Value = withOpacity;
                });
            }
        }
    }
}
