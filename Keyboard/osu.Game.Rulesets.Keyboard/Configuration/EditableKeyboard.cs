// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Linq;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Framework.Utils;
using osu.Game.Rulesets.Keyboard.UI;
using osuTK;

namespace osu.Game.Rulesets.Keyboard.Configuration
{
    /// <summary>
    /// The big keyboard in the key look editor: keys can be clicked, light up while held on the real keyboard,
    /// and example notes fill them, so the look is seen as it will be in a map.
    /// </summary>
    public partial class EditableKeyboard : KeyboardPreview
    {
        private const double note_interval = 520;
        private const double note_duration = 1000;

        private static readonly Colour4[] note_colours = { Colour4.FromHex("66CCFF"), Colour4.FromHex("FF66AA"), Colour4.FromHex("B3D944") };

        private readonly Action<KeyboardAction> clicked;
        private readonly Dictionary<KeyboardAction, KeyPressHighlight> highlights = new Dictionary<KeyboardAction, KeyPressHighlight>();
        private readonly List<KeyTarget> targets = new List<KeyTarget>();

        private Func<KeyDefinition, bool> isSelected = _ => false;
        private int notes;

        public EditableKeyboard(KeyboardRulesetConfigManager config, Action<KeyboardAction> clicked)
            : base(config)
        {
            this.clicked = clicked;
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();
            Scheduler.AddDelayed(addNote, note_interval, true);
        }

        /// <summary>Outlines the keys the controls change.</summary>
        public void ShowSelection(Func<KeyDefinition, bool> selected)
        {
            isSelected = selected;
            targets.ForEach(t => t.SetSelected(selected(t.Key)));
        }

        protected override void Rebuild()
        {
            base.Rebuild();

            TopLayer.Clear();
            highlights.Clear();
            targets.Clear();

            foreach (var key in Layout.Keys)
            {
                TopLayer.Add(highlights[key.Action] = new KeyPressHighlight(key, Layout, Style));

                var target = new KeyTarget(key, Style) { Action = () => clicked(key.Action) };
                target.SetSelected(isSelected(key));
                targets.Add(target);
                TopLayer.Add(target);
            }
        }

        private void addNote()
        {
            var keys = Layout.Keys.Where(k => k.Playable && k.Action != KeyboardAction.Space).ToList();
            var key = keys[RNG.Next(keys.Count)];

            var note = new Container
            {
                Size = new Vector2(KeyboardPlayfield.KEY_SIZE),
                Position = key.Centre * KeyboardPlayfield.KEY_SIZE,
                Origin = Anchor.Centre,
                Padding = new MarginPadding(Style.CellPadding),
                Scale = new Vector2(0.02f),
                Child = new KeyFace
                {
                    RelativeSizeAxes = Axes.Both,
                    WantedCornerRadius = Style.CornerRadius,
                    Child = new Box { RelativeSizeAxes = Axes.Both, Colour = note_colours[notes++ % note_colours.Length].Opacity(0.85f) },
                },
            };

            NoteLayer.Add(note);
            note.ScaleTo(1, note_duration).Then().ScaleTo(1.25f, 250, Easing.OutQuint).FadeOut(250, Easing.OutQuint).Expire();
        }

        protected override bool OnKeyDown(KeyDownEvent e)
        {
            if (e.Repeat || e.ControlPressed || e.AltPressed || e.SuperPressed)
                return base.OnKeyDown(e);

            return setHeld(e, true) || base.OnKeyDown(e);
        }

        protected override void OnKeyUp(KeyUpEvent e)
        {
            setHeld(e, false);
            base.OnKeyUp(e);
        }

        private bool setHeld(KeyboardEvent e, bool held)
        {
            foreach (var key in Layout.Keys)
            {
                if (key.Key != KeyCombination.FromKey(e.Key))
                    continue;

                highlights[key.Action].SetHeld(held);
                return true;
            }

            return false;
        }

        /// <summary>The clickable area of one key, with the outline shown while it is selected.</summary>
        public partial class KeyTarget : ClickableContainer
        {
            public KeyDefinition Key { get; }

            public bool Selected { get; private set; }

            private readonly KeyFace hover;
            private readonly KeyFace outline;

            public KeyTarget(KeyDefinition key, KeyStyle style)
            {
                Key = key;
                Size = new Vector2(key.Width, 1) * KeyboardPlayfield.KEY_SIZE;
                Position = new Vector2(key.X, key.Y) * KeyboardPlayfield.KEY_SIZE;

                Child = new Container
                {
                    RelativeSizeAxes = Axes.Both,
                    Padding = new MarginPadding(Math.Max(0, style.CellPadding - 3)),
                    Children = new Drawable[]
                    {
                        hover = face(style, 0, Colour4.White.Opacity(0.12f)),
                        outline = face(style, 4, Colour4.Transparent),
                    },
                };
                hover.Alpha = 0;
            }

            private static KeyFace face(KeyStyle style, float border, Colour4 fill) => new KeyFace
            {
                RelativeSizeAxes = Axes.Both,
                WantedCornerRadius = style.CornerRadius + 3,
                BorderThickness = border,
                BorderColour = Colour4.FromHex("FFCC22"),
                // AlwaysPresent: a border is only drawn around something.
                Child = new Box { RelativeSizeAxes = Axes.Both, Colour = fill, AlwaysPresent = true },
            };

            public void SetSelected(bool selected)
            {
                Selected = selected;
                outline.Alpha = selected ? 1 : 0;
            }

            protected override bool OnHover(HoverEvent e)
            {
                hover.FadeIn(80);
                return base.OnHover(e);
            }

            protected override void OnHoverLost(HoverLostEvent e)
            {
                hover.FadeOut(150);
                base.OnHoverLost(e);
            }
        }
    }
}
