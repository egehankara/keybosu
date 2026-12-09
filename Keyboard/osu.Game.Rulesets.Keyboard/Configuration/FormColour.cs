// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.UserInterface;
using osu.Framework.Input.Events;
using osu.Framework.Localisation;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterfaceV2;
using osuTK;

namespace osu.Game.Rulesets.Keyboard.Configuration
{
    /// <summary>
    /// One colour setting in osu!'s current settings style: a caption with a swatch of the colour on the right.
    /// Clicking it opens osu!'s colour picker (hue, saturation, hex and a palette) right under it; clicking again closes it.
    /// The picker has no opacity control, so the colour keeps the opacity it already had.
    /// </summary>
    public partial class FormColour : CompositeDrawable, IFormControl, IHasCurrentValue<Colour4>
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
        public bool Expanded => picker.State.Value == Visibility.Visible;

        private const float swatch_size = 30;

        private Container header = null!;
        private Box swatch = null!;
        private OsuSpriteText hexText = null!;
        private PickerContainer picker = null!;
        private FormControlBackground background = null!;

        public FormColour()
        {
            RelativeSizeAxes = Axes.X;
            AutoSizeAxes = Axes.Y;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            InternalChildren = new Drawable[]
            {
                background = new FormControlBackground(),
                new FillFlowContainer
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Direction = FillDirection.Vertical,
                    Padding = new MarginPadding(9),
                    Spacing = new Vector2(0, 9),
                    Children = new Drawable[]
                    {
                        header = new Container
                        {
                            RelativeSizeAxes = Axes.X,
                            Height = swatch_size,
                            Children = new Drawable[]
                            {
                                new FormFieldCaption
                                {
                                    Anchor = Anchor.CentreLeft,
                                    Origin = Anchor.CentreLeft,
                                    Caption = Caption,
                                    TooltipText = HintText,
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
                                            Font = OsuFont.Style.Body,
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
                        picker = new PickerContainer(),
                    },
                },
            };
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            picker.Picker.Suggestions.BindTo(Suggestions);

            Current.BindValueChanged(e =>
            {
                swatch.Colour = e.NewValue;
                hexText.Text = e.NewValue.ToHex();

                var opaque = e.NewValue.Opacity(1);
                if (picker.Picker.Current.Value != opaque)
                    picker.Picker.Current.Value = opaque;

                ValueChanged?.Invoke();
            }, true);

            picker.Picker.Current.BindValueChanged(e =>
            {
                // The picker only knows opaque colours: keep the opacity this setting already has.
                var withOpacity = e.NewValue.Opacity(Current.Value.A);
                if (!Current.Disabled && Current.Value != withOpacity)
                    Current.Value = withOpacity;
            });

            Current.BindDisabledChanged(disabled => background.VisualStyle = disabled ? VisualStyle.Disabled : VisualStyle.Normal, true);
        }

        protected override bool OnClick(ClickEvent e)
        {
            if (Current.Disabled)
                return false;

            picker.ToggleVisibility();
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

        private partial class PickerContainer : VisibilityContainer
        {
            public readonly OsuColourPicker Picker;

            public PickerContainer()
            {
                RelativeSizeAxes = Axes.X;
                AutoSizeAxes = Axes.Y;
                AutoSizeDuration = 200;
                AutoSizeEasing = Easing.OutQuint;

                Child = Picker = new OsuColourPicker
                {
                    Anchor = Anchor.TopCentre,
                    Origin = Anchor.TopCentre,
                };
            }

            protected override void PopIn() => this.FadeIn(200, Easing.OutQuint);

            protected override void PopOut() => this.FadeOut(200, Easing.OutQuint);

            // Clicks inside the open picker are for the picker: they must not reach the row and close it.
            protected override bool OnClick(ClickEvent e) => true;

            public override bool IsPresent => State.Value == Visibility.Visible || base.IsPresent;
        }
    }
}
