// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Colour;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osuTK;

namespace osu.Game.Rulesets.Keyboard.UI
{
    /// <summary>
    /// The face of one key: a dark rounded square (plus the bump on F and J). Drawn below the notes.
    /// The letter is drawn separately by <see cref="KeyLabel"/>, above the notes, so a filling square never hides it.
    /// Positioned using fractions of the keyboard so it scales with the screen.
    /// </summary>
    public partial class KeyBackground : CompositeDrawable
    {
        /// <summary>Face colour of highlighted home row keys by default: a warm light grey, clearly lighter than the other keys.</summary>
        public static Colour4 HOME_ROW_FACE => KeyStyle.DEFAULT.HomeRowFill;

        /// <summary>The look this key is drawn with.</summary>
        public KeyStyle Style { get; }

        /// <summary>The key this is drawn for, or null for shapes that are only drawn.</summary>
        public KeyboardAction? Action { get; }

        /// <summary>Whether this key is drawn as a home row key.</summary>
        public bool IsHomeRowHighlighted { get; }

        /// <summary>Whether this key has the index-finger bump (always on F and J, like a real keyboard).</summary>
        public bool HasBump { get; }

        /// <summary>Whether this key is drawn dim, because notes never land on it.</summary>
        public bool IsDimmed { get; }

        public KeyBackground(KeyDefinition key, KeyboardLayout layout, bool highlightHomeRow = false, bool inUse = true, KeyStyle? style = null)
            : this(key.X, key.Y, key.Width, 1, layout, style ?? KeyStyle.DEFAULT, !key.Playable || !inUse, key.Action,
                highlightHomeRow && KeyboardLayout.HOME_ROW.Contains(key.Action),
                KeyboardLayout.INDEX_FINGER_BUMPS.Contains(key.Action))
        {
        }

        public KeyBackground(DecorativeKey key, KeyboardLayout layout, KeyStyle? style = null)
            : this(key.X, key.Y, key.Width, key.Height, layout, style ?? KeyStyle.DEFAULT, true, null, false, false)
        {
        }

        private KeyBackground(float x, float y, float width, float height, KeyboardLayout layout, KeyStyle style, bool dim,
                              KeyboardAction? action, bool homeRow, bool bump)
        {
            Action = action;
            Style = style;
            IsDimmed = dim;
            IsHomeRowHighlighted = homeRow;
            HasBump = bump;

            // Keys that notes never land on are drawn dim.
            if (dim)
                Alpha = style.UnusedKeyOpacity / 100;

            RelativePositionAxes = Axes.Both;
            RelativeSizeAxes = Axes.Both;
            Size = new Vector2(width / layout.Width, height / layout.Height);
            Position = new Vector2(x / layout.Width, y / layout.Height);
            Padding = new MarginPadding(style.CellPadding);

            var edge = homeRow ? style.HomeRowBorder : style.Border;

            var face = new KeyFace
            {
                RelativeSizeAxes = Axes.Both,
                WantedCornerRadius = style.CornerRadius,
                // Home row keys get a lighter, neutral grey face by default, like the contrasting keycaps on real keyboards.
                // The edge can fade towards the bottom, a little like light falling on a keycap.
                BorderThickness = style.BorderThickness,
                BorderColour = ColourInfo.GradientVertical(edge, edge.MultiplyAlpha(1 - style.BorderFade / 100)),
                Child = new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = homeRow ? style.HomeRowFill : style.Fill,
                },
            };

            if (bump)
            {
                // The little ridge real keyboards have on F and J.
                face.Add(new Circle
                {
                    Anchor = Anchor.BottomCentre,
                    Origin = Anchor.BottomCentre,
                    RelativeSizeAxes = Axes.Both,
                    RelativePositionAxes = Axes.Y,
                    Size = new Vector2(0.32f, 0.06f),
                    Y = -0.12f,
                    Colour = Colour4.White.Opacity(0.9f),
                });
            }

            InternalChild = face;
        }
    }
}
