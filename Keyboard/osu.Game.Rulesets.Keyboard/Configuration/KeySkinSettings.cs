// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Cursor;
using osu.Framework.Graphics.UserInterface;
using osu.Framework.Localisation;
using osu.Game.Graphics;
using osu.Game.Graphics.UserInterface;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays;
using osu.Game.Overlays.Dialog;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Keyboard.Localisation;
using osu.Game.Rulesets.Keyboard.UI;
using osuTK;

namespace osu.Game.Rulesets.Keyboard.Configuration
{
    /// <summary>
    /// Choosing, naming and deleting key skins (see <see cref="KeySkins"/>), laid out like osu!'s own skin settings:
    /// the list, then rename / new / delete side by side.
    /// Choosing a skin puts its look into the key look settings; a new skin stores whatever those settings are now.
    /// </summary>
    public partial class KeySkinSettings : FillFlowContainer
    {
        private readonly KeyboardRulesetConfigManager config;

        public KeySkins Skins { get; }

        public SkinDropdown Dropdown { get; private set; } = null!;

        public NameButton RenameButton { get; private set; } = null!;

        public NameButton NewButton { get; private set; } = null!;

        public DangerousSettingsButtonV2 DeleteButton { get; private set; } = null!;

        [Resolved]
        private IDialogOverlay? dialogOverlay { get; set; }

        private Bindable<string> selected = null!;

        public KeySkinSettings(KeyboardRulesetConfigManager config)
        {
            this.config = config;
            Skins = new KeySkins(config);

            RelativeSizeAxes = Axes.X;
            AutoSizeAxes = Axes.Y;
            Direction = FillDirection.Vertical;
            Spacing = new Vector2(0, 5);
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            selected = config.GetBindable<string>(KeyboardRulesetSetting.SelectedKeySkin);

            // A skin that was deleted outside the game (or a broken setting) falls back to Default.
            if (Skins.Get(selected.Value) == null)
                selected.Value = KeySkins.DEFAULT_NAME;

            Children = new Drawable[]
            {
                new SettingsItemV2(Dropdown = new SkinDropdown
                {
                    Caption = KeyboardStrings.KeySkin,
                    HintText = KeyboardStrings.KeySkinTooltip,
                    Items = Skins.Names,
                    Current = selected,
                })
                {
                    // "Default" is one of the skins here, not a value to revert to.
                    ShowRevertToDefaultButton = false,
                },
                new FillFlowContainer
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Direction = FillDirection.Horizontal,
                    Padding = SettingsPanel.CONTENT_PADDING,
                    Children = new Drawable[]
                    {
                        RenameButton = new NameButton(KeyboardStrings.RenameKeySkin, () => selected.Value, Rename)
                        {
                            Padding = new MarginPadding { Right = 2.5f }, RelativeSizeAxes = Axes.X, Width = 1 / 3f,
                        },
                        NewButton = new NameButton(KeyboardStrings.NewKeySkin, () => string.Empty, Create)
                        {
                            Padding = new MarginPadding { Horizontal = 2.5f }, RelativeSizeAxes = Axes.X, Width = 1 / 3f,
                        },
                        DeleteButton = new DangerousSettingsButtonV2
                        {
                            Padding = new MarginPadding { Left = 2.5f }, RelativeSizeAxes = Axes.X, Width = 1 / 3f,
                            Text = KeyboardStrings.DeleteKeySkin,
                            Action = askToDelete,
                        },
                    },
                },
            };
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            // Only a choice the player makes applies a skin: loading the settings must not overwrite their look.
            selected.BindValueChanged(e =>
            {
                Skins.Apply(e.NewValue);
                updateButtons();
            });

            updateButtons();
        }

        /// <summary>Saves the current look as a new skin and chooses it.</summary>
        public void Create(string name)
        {
            if (Skins.Get(name.Trim()) != null)
                return;

            string? saved = Skins.SaveCurrent(name);

            if (saved == null)
                return;

            Dropdown.Items = Skins.Names;
            // Choosing the skin just saved re-applies the same look, so nothing visibly changes.
            selected.Value = saved;
        }

        /// <summary>Gives the chosen skin a new name; the look does not change.</summary>
        public void Rename(string name)
        {
            string? renamed = Skins.Rename(selected.Value, name);

            if (renamed == null)
                return;

            Dropdown.Items = Skins.Names;
            selected.Value = renamed;
        }

        /// <summary>Deletes the chosen skin; the look stays as it is.</summary>
        public void Delete()
        {
            string name = selected.Value;

            if (name == KeySkins.DEFAULT_NAME)
                return;

            // Keep the look: going back to Default would otherwise apply the default look.
            var look = KeyStyle.FromConfig(config);
            selected.Value = KeySkins.DEFAULT_NAME;
            Skins.Apply(look);
            Skins.Delete(name);
            Dropdown.Items = Skins.Names;
        }

        private void askToDelete()
        {
            if (dialogOverlay == null)
                Delete();
            else
                dialogOverlay.Push(new DeleteDialog(selected.Value, Delete));
        }

        private void updateButtons()
        {
            bool named = selected.Value != KeySkins.DEFAULT_NAME;
            RenameButton.Enabled.Value = named;
            DeleteButton.Enabled.Value = named;
        }

        public partial class SkinDropdown : FormDropdown<string>
        {
            // The built-in skin is shown in the game's language; saved skins keep the name the player gave them.
            protected override LocalisableString GenerateItemText(string item)
                => item == KeySkins.DEFAULT_NAME ? KeyboardStrings.DefaultKeySkin : item;
        }

        /// <summary>A button that asks for a name in a small popover, like osu!'s rename skin button.</summary>
        public partial class NameButton : SettingsButtonV2, IHasPopover
        {
            private readonly Func<string> startText;
            private readonly Action<string> done;

            public NameButton(LocalisableString text, Func<string> startText, Action<string> done)
            {
                this.startText = startText;
                this.done = done;
                Text = text;
                Action = this.ShowPopover;
            }

            public Popover GetPopover() => new NamePopover(startText(), done);
        }

        private partial class NamePopover : OsuPopover
        {
            private readonly FocusedTextBox textBox;
            private readonly Action<string> done;

            public NamePopover(string text, Action<string> done)
            {
                this.done = done;
                AutoSizeAxes = Axes.Both;
                Origin = Anchor.TopCentre;

                RoundedButton saveButton;

                Child = new FillFlowContainer
                {
                    Direction = FillDirection.Vertical,
                    AutoSizeAxes = Axes.Y,
                    Width = 250,
                    Spacing = new Vector2(10f),
                    Children = new Drawable[]
                    {
                        textBox = new FocusedTextBox
                        {
                            PlaceholderText = KeyboardStrings.KeySkinNamePlaceholder,
                            FontSize = OsuFont.DEFAULT_FONT_SIZE,
                            RelativeSizeAxes = Axes.X,
                            SelectAllOnFocus = true,
                            LengthLimit = 32,
                            Text = text,
                        },
                        saveButton = new RoundedButton
                        {
                            Height = 40,
                            RelativeSizeAxes = Axes.X,
                            Text = KeyboardStrings.SaveKeySkin,
                        },
                    },
                };

                saveButton.Action += save;
                textBox.OnCommit += (_, _) => save();
            }

            protected override void PopIn()
            {
                textBox.TakeFocus();
                base.PopIn();
            }

            private void save()
            {
                done(textBox.Text);
                this.HidePopover();
            }
        }

        private partial class DeleteDialog : DeletionDialog
        {
            public DeleteDialog(string name, Action delete)
            {
                BodyText = name;
                DangerousAction = delete;
            }
        }
    }
}
