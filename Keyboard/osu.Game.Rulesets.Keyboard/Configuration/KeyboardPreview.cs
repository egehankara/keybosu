// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Game.Rulesets.Keyboard.UI;
using osuTK;

namespace osu.Game.Rulesets.Keyboard.Configuration
{
    /// <summary>
    /// A small copy of the keyboard in the settings, drawn with the current look settings.
    /// It is rebuilt the moment any of them changes, so the player sees what they will get without starting a map.
    /// </summary>
    public partial class KeyboardPreview : CompositeDrawable
    {
        private static readonly KeyboardRulesetSetting[] watched =
        {
            KeyboardRulesetSetting.Layout,
            KeyboardRulesetSetting.HighlightHomeRow,
            KeyboardRulesetSetting.KeyGap,
            KeyboardRulesetSetting.KeyCornerRadius,
            KeyboardRulesetSetting.KeyBorderThickness,
            KeyboardRulesetSetting.KeyFillColour,
            KeyboardRulesetSetting.KeyBorderColour,
            KeyboardRulesetSetting.HomeRowFillColour,
            KeyboardRulesetSetting.HomeRowBorderColour,
            KeyboardRulesetSetting.KeyBorderFade,
            KeyboardRulesetSetting.UnusedKeyOpacity,
            KeyboardRulesetSetting.KeyPressColour,
            KeyboardRulesetSetting.KeyLetterColour,
            KeyboardRulesetSetting.KeyColours,
        };

        private readonly KeyboardRulesetConfigManager config;
        private readonly Container space;
        private readonly Container faces = new Container { RelativeSizeAxes = Axes.Both };
        private readonly Container labels = new Container { RelativeSizeAxes = Axes.Both };

        /// <summary>Between the keys and their letters, where notes are. In key space, like everything here.</summary>
        protected Container NoteLayer { get; } = new Container { RelativeSizeAxes = Axes.Both };

        /// <summary>Above the letters.</summary>
        protected Container TopLayer { get; } = new Container { RelativeSizeAxes = Axes.Both };

        /// <summary>The keyboard drawn.</summary>
        public KeyboardLayout Layout { get; private set; } = KeyboardLayout.Default;

        /// <summary>One or more of the look settings changed, and the preview shows it.</summary>
        public event Action? Changed;

        /// <summary>The look the preview is drawn with right now. For tests.</summary>
        public KeyStyle Style { get; private set; } = KeyStyle.DEFAULT;

        public KeyboardPreview(KeyboardRulesetConfigManager config)
        {
            this.config = config;

            RelativeSizeAxes = Axes.X;
            Padding = new MarginPadding { Vertical = 10 };
            InternalChild = space = new Container { Children = new Drawable[] { faces, NoteLayer, labels, TopLayer } };
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            foreach (var setting in watched)
            {
                switch (setting)
                {
                    case KeyboardRulesetSetting.Layout: watch<KeyboardLayoutType>(setting); break;
                    case KeyboardRulesetSetting.HighlightHomeRow: watch<bool>(setting); break;

                    case KeyboardRulesetSetting.KeyGap:
                    case KeyboardRulesetSetting.KeyCornerRadius:
                    case KeyboardRulesetSetting.KeyBorderThickness:
                    case KeyboardRulesetSetting.KeyBorderFade:
                    case KeyboardRulesetSetting.UnusedKeyOpacity:
                        watch<float>(setting);
                        break;

                    default: watch<string>(setting); break;
                }
            }

            Rebuild();
        }

        // Bound copies of the settings, kept so they keep following the config while the preview is shown.
        private readonly List<IBindable> bindables = new List<IBindable>();

        private void watch<T>(KeyboardRulesetSetting setting)
        {
            var bindable = config.GetBindable<T>(setting);
            bindable.BindValueChanged(_ => Scheduler.AddOnce(change));
            bindables.Add(bindable);
        }

        private void change()
        {
            Rebuild();
            Changed?.Invoke();
        }

        protected virtual void Rebuild()
        {
            var layout = Layout = KeyboardLayout.Create(config.Get<KeyboardLayoutType>(KeyboardRulesetSetting.Layout));
            bool highlightHomeRow = config.Get<bool>(KeyboardRulesetSetting.HighlightHomeRow);

            Style = KeyStyle.FromConfig(config);

            space.Size = new Vector2(layout.Width, layout.Height) * KeyboardPlayfield.KEY_SIZE;
            faces.Children = layout.Decorations.Select(d => new KeyBackground(d, layout, Style))
                                   .Concat(layout.Keys.Select(k => new KeyBackground(k, layout, highlightHomeRow, true, Style)))
                                   .ToArray();
            labels.Children = layout.Decorations.Select(d => new KeyLabel(d, layout, Style))
                                    .Concat(layout.Keys.Select(k => new KeyLabel(k, layout, highlightHomeRow, true, Style)))
                                    .ToArray();
        }

        protected override void Update()
        {
            base.Update();

            // The keyboard is drawn in its own fixed-size space (like in a map) and scaled to the width of the settings.
            float width = DrawWidth - Padding.TotalHorizontal;

            if (width > 0 && space.Width > 0)
            {
                float scale = width / space.Width;
                space.Scale = new Vector2(scale);
                Height = space.Height * scale + Padding.TotalVertical;
            }
        }
    }
}
