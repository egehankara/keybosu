// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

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
        };

        private readonly KeyboardRulesetConfigManager config;
        private readonly Container space;

        /// <summary>The look the preview is drawn with right now. For tests.</summary>
        public KeyStyle Style { get; private set; } = KeyStyle.DEFAULT;

        public KeyboardPreview(KeyboardRulesetConfigManager config)
        {
            this.config = config;

            RelativeSizeAxes = Axes.X;
            Padding = new MarginPadding { Vertical = 10 };
            InternalChild = space = new Container();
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

            rebuild();
        }

        // Bound copies of the settings, kept so they keep following the config while the preview is shown.
        private readonly List<IBindable> bindables = new List<IBindable>();

        private void watch<T>(KeyboardRulesetSetting setting)
        {
            var bindable = config.GetBindable<T>(setting);
            bindable.BindValueChanged(_ => Scheduler.AddOnce(rebuild));
            bindables.Add(bindable);
        }

        private void rebuild()
        {
            var layout = KeyboardLayout.Create(config.Get<KeyboardLayoutType>(KeyboardRulesetSetting.Layout));
            bool highlightHomeRow = config.Get<bool>(KeyboardRulesetSetting.HighlightHomeRow);

            Style = KeyStyle.FromConfig(config);

            space.Size = new Vector2(layout.Width, layout.Height) * KeyboardPlayfield.KEY_SIZE;
            space.Children = layout.Decorations.Select(d => (Drawable)new KeyBackground(d, layout, Style))
                                   .Concat(layout.Keys.Select(k => new KeyBackground(k, layout, highlightHomeRow, true, Style)))
                                   .Concat(layout.Decorations.Select(d => (Drawable)new KeyLabel(d, layout)))
                                   .Concat(layout.Keys.Select(k => new KeyLabel(k, layout, highlightHomeRow)))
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
