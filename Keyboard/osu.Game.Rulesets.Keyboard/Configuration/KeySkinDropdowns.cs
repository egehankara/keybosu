// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics.UserInterface;
using osu.Framework.Localisation;
using osu.Game.Graphics.UserInterface;
using osu.Game.Graphics.UserInterfaceV2;

namespace osu.Game.Rulesets.Keyboard.Configuration
{
    /// <summary>Keeps a dropdown showing the key skins there are and the chosen one, and applies the one the player picks.</summary>
    public class KeySkinChoice
    {
        private readonly Dropdown<string> dropdown;
        private readonly KeySkins skins;

        // Kept so they keep following the config for as long as the dropdown is there.
        private readonly Bindable<string> saved;
        private readonly Bindable<string> selected;

        private bool refreshing;

        public KeySkinChoice(Dropdown<string> dropdown, KeyboardRulesetConfigManager config, LocalisationManager localisation)
        {
            this.dropdown = dropdown;
            skins = new KeySkins(config);
            saved = config.GetBindable<string>(KeyboardRulesetSetting.KeySkins);
            selected = config.GetBindable<string>(KeyboardRulesetSetting.SelectedKeySkin);

            dropdown.Current.Default = KeySkins.DEFAULT_NAME;
            saved.BindValueChanged(_ => refresh());
            selected.BindValueChanged(_ => refresh(), true);
            dropdown.Current.BindValueChanged(e =>
            {
                if (refreshing)
                    return;

                string chosen = e.NewValue;
                // Earlier versions let the Default look be changed without saving it anywhere.
                skins.KeepLook(localisation);
                skins.Choose(chosen);
            });
        }

        /// <summary>Stops following the config. Changing the items of a dropdown that is gone crashes.</summary>
        public void Unbind()
        {
            saved.UnbindAll();
            selected.UnbindAll();
        }

        private void refresh()
        {
            refreshing = true;

            if (!dropdown.Items.SequenceEqual(skins.Names))
                dropdown.Items = skins.Names;

            // A skin that is gone (or a broken setting) shows as Default.
            dropdown.Current.Value = skins.Get(selected.Value) == null ? KeySkins.DEFAULT_NAME : selected.Value;
            refreshing = false;
        }
    }

    /// <summary>The list of key skins in the settings.</summary>
    public partial class KeySkinFormDropdown : FormDropdown<string>
    {
        // Holds on to the settings it follows.
        private KeySkinChoice? choice;

        private readonly KeyboardRulesetConfigManager config;

        public KeySkinFormDropdown(KeyboardRulesetConfigManager config)
        {
            this.config = config;
        }

        [BackgroundDependencyLoader]
        private void load(LocalisationManager localisation) => choice = new KeySkinChoice(this, config, localisation);

        protected override void Dispose(bool isDisposing)
        {
            choice?.Unbind();
            base.Dispose(isDisposing);
        }

        protected override LocalisableString GenerateItemText(string item) => KeySkins.DisplayName(item);
    }

    /// <summary>The list of key skins in the editor's top bar.</summary>
    public partial class KeySkinDropdown : OsuDropdown<string>
    {
        private KeySkinChoice? choice;

        private readonly KeyboardRulesetConfigManager config;

        public KeySkinDropdown(KeyboardRulesetConfigManager config)
        {
            this.config = config;
        }

        [BackgroundDependencyLoader]
        private void load(LocalisationManager localisation) => choice = new KeySkinChoice(this, config, localisation);

        protected override void Dispose(bool isDisposing)
        {
            choice?.Unbind();
            base.Dispose(isDisposing);
        }

        protected override LocalisableString GenerateItemText(string item) => KeySkins.DisplayName(item);
    }
}
