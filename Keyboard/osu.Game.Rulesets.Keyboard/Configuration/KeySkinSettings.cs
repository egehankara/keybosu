// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Localisation;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Keyboard.Localisation;
using osuTK;

namespace osu.Game.Rulesets.Keyboard.Configuration
{
    /// <summary>
    /// Choosing, saving and deleting key skins (see <see cref="KeySkins"/>).
    /// Choosing a skin puts its look into the key look settings; saving stores whatever those settings are now.
    /// The settings panel shows only the list; the key look editor also shows the name box and the save and delete buttons.
    /// </summary>
    public partial class KeySkinSettings : FillFlowContainer
    {
        private readonly KeyboardRulesetConfigManager config;

        public KeySkins Skins { get; }

        public SkinDropdown Dropdown { get; private set; } = null!;

        public FormTextBox NameBox { get; private set; } = null!;

        public SettingsButtonV2 SaveButton { get; private set; } = null!;

        public SettingsButtonV2 RenameButton { get; private set; } = null!;

        public SettingsButtonV2 DeleteButton { get; private set; } = null!;

        private Bindable<string> selected = null!;
        private readonly Bindable<string> newName = new Bindable<string>(string.Empty);

        private readonly bool editing;

        public KeySkinSettings(KeyboardRulesetConfigManager config, bool editing = true)
        {
            this.config = config;
            this.editing = editing;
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
            };

            if (!editing)
                return;

            AddRange(new Drawable[]
            {
                new SettingsItemV2(NameBox = new FormTextBox
                {
                    Caption = KeyboardStrings.KeySkinName,
                    PlaceholderText = KeyboardStrings.KeySkinNamePlaceholder,
                    LengthLimit = 32,
                    Current = newName,
                })
                {
                    ShowRevertToDefaultButton = false,
                },
                SaveButton = new SettingsButtonV2
                {
                    Text = KeyboardStrings.SaveKeySkin,
                    Action = save,
                },
                RenameButton = new SettingsButtonV2
                {
                    Text = KeyboardStrings.RenameKeySkin,
                    Action = rename,
                },
                DeleteButton = new SettingsButtonV2
                {
                    Text = KeyboardStrings.DeleteKeySkin,
                    Action = delete,
                },
            });
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            // Only a choice the player makes applies a skin: loading the settings must not overwrite their look.
            selected.BindValueChanged(e =>
            {
                Skins.Apply(e.NewValue);

                if (editing)
                    updateButtons();
            });

            if (editing)
                newName.BindValueChanged(_ => updateButtons(), true);
        }

        private void save()
        {
            string? name = Skins.SaveCurrent(newName.Value);

            if (name == null)
                return;

            Dropdown.Items = Skins.Names;
            // Selecting the skin just saved re-applies the same look, so nothing visibly changes.
            selected.Value = name;
            newName.Value = string.Empty;
        }

        private void rename()
        {
            string? name = Skins.Rename(selected.Value, newName.Value);

            if (name == null)
                return;

            Dropdown.Items = Skins.Names;
            selected.Value = name;
            newName.Value = string.Empty;
        }

        private void delete()
        {
            if (!Skins.Delete(selected.Value))
                return;

            // The look stays as it is; only the saved skin goes away.
            selected.Value = KeySkins.DEFAULT_NAME;
            Dropdown.Items = Skins.Names;
        }

        private void updateButtons()
        {
            string name = newName.Value.Trim();
            SaveButton.Enabled.Value = name.Length > 0 && !string.Equals(name, KeySkins.DEFAULT_NAME, System.StringComparison.OrdinalIgnoreCase);
            bool named = selected.Value != KeySkins.DEFAULT_NAME;
            RenameButton.Enabled.Value = named && SaveButton.Enabled.Value;
            DeleteButton.Enabled.Value = named;
        }

        public partial class SkinDropdown : FormDropdown<string>
        {
            // The built-in skin is shown in the game's language; saved skins keep the name the player gave them.
            protected override LocalisableString GenerateItemText(string item)
                => item == KeySkins.DEFAULT_NAME ? KeyboardStrings.DefaultKeySkin : item;
        }
    }
}
