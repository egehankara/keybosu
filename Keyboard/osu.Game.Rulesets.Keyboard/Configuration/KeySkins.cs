// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using osu.Framework.Graphics;
using osu.Game.Rulesets.Keyboard.UI;

namespace osu.Game.Rulesets.Keyboard.Configuration
{
    /// <summary>
    /// Key looks the player saved under a name, so they can switch between them in one click.
    /// They are kept as JSON text in one setting; "Default" is built in, always first, and can't be changed or deleted.
    /// </summary>
    public class KeySkins
    {
        public const string DEFAULT_NAME = "Default";

        private readonly KeyboardRulesetConfigManager config;

        public KeySkins(KeyboardRulesetConfigManager config)
        {
            this.config = config;
        }

        /// <summary>Every skin name: "Default" first, then the saved ones in the order they were first saved.</summary>
        public IReadOnlyList<string> Names => new[] { DEFAULT_NAME }.Concat(load().Select(s => s.Name)).ToList();

        /// <summary>The look saved under <paramref name="name"/>, or null if there is none.</summary>
        public KeyStyle? Get(string name)
        {
            if (isDefault(name))
                return KeyStyle.DEFAULT;

            return load().FirstOrDefault(s => sameName(s.Name, name))?.ToStyle();
        }

        /// <summary>Saves the current look under <paramref name="name"/>, replacing a skin with the same name. Returns the name used.</summary>
        public string? SaveCurrent(string name)
        {
            name = name.Trim();

            if (name.Length == 0 || isDefault(name))
                return null;

            var skins = load();
            var saved = SavedSkin.From(name, KeyStyle.FromConfig(config));
            int existing = skins.FindIndex(s => sameName(s.Name, name));

            if (existing >= 0)
                skins[existing] = saved;
            else
                skins.Add(saved);

            store(skins);
            return name;
        }

        /// <summary>Gives the saved skin <paramref name="name"/> a new name. Returns the new name, or null if it cannot be used.</summary>
        public string? Rename(string name, string newName)
        {
            newName = newName.Trim();

            if (newName.Length == 0 || isDefault(newName) || isDefault(name))
                return null;

            var skins = load();
            int index = skins.FindIndex(s => sameName(s.Name, name));

            if (index < 0 || skins.Exists(s => sameName(s.Name, newName) && !sameName(s.Name, name)))
                return null;

            skins[index] = skins[index] with { Name = newName };
            store(skins);
            return newName;
        }

        public bool Delete(string name)
        {
            var skins = load();

            if (skins.RemoveAll(s => sameName(s.Name, name)) == 0)
                return false;

            store(skins);
            return true;
        }

        /// <summary>Puts the look saved under <paramref name="name"/> into the key look settings.</summary>
        public bool Apply(string name)
        {
            var style = Get(name);

            if (style == null)
                return false;

            Apply(style);
            return true;
        }

        /// <summary>Puts <paramref name="style"/> into the key look settings.</summary>
        public void Apply(KeyStyle style)
        {
            config.SetValue(KeyboardRulesetSetting.KeyGap, style.Gap);
            config.SetValue(KeyboardRulesetSetting.KeyCornerRadius, style.CornerRadius);
            config.SetValue(KeyboardRulesetSetting.KeyBorderThickness, style.BorderThickness);
            config.SetValue(KeyboardRulesetSetting.KeyFillColour, style.Fill.ToHex());
            config.SetValue(KeyboardRulesetSetting.KeyBorderColour, style.Border.ToHex());
            config.SetValue(KeyboardRulesetSetting.HomeRowFillColour, style.HomeRowFill.ToHex());
            config.SetValue(KeyboardRulesetSetting.HomeRowBorderColour, style.HomeRowBorder.ToHex());
            config.SetValue(KeyboardRulesetSetting.KeyBorderFade, style.BorderFade);
            config.SetValue(KeyboardRulesetSetting.UnusedKeyOpacity, style.UnusedKeyOpacity);
            config.SetValue(KeyboardRulesetSetting.KeyPressColour, style.Press.ToHex());
        }

        private static bool isDefault(string name) => sameName(name.Trim(), DEFAULT_NAME);

        private static bool sameName(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

        private List<SavedSkin> load()
        {
            string json = config.Get<string>(KeyboardRulesetSetting.KeySkins);

            if (string.IsNullOrWhiteSpace(json))
                return new List<SavedSkin>();

            try
            {
                // Anything broken (hand-edited settings, an older format) is skipped rather than lost silently later.
                return (JsonSerializer.Deserialize<List<SavedSkin>>(json) ?? new List<SavedSkin>())
                       .Where(s => !string.IsNullOrWhiteSpace(s.Name) && !isDefault(s.Name))
                       .ToList();
            }
            catch (JsonException)
            {
                return new List<SavedSkin>();
            }
        }

        private void store(List<SavedSkin> skins) => config.SetValue(KeyboardRulesetSetting.KeySkins, JsonSerializer.Serialize(skins));

        /// <summary>
        /// One saved skin as it is written in the settings file. Colours are #RRGGBBAA text.
        /// Effects saved before they existed read back as the default look.
        /// </summary>
        public record SavedSkin(string Name, float Gap, float CornerRadius, float BorderThickness,
                                string Fill, string Border, string HomeRowFill, string HomeRowBorder,
                                float BorderFade = 68, float UnusedKeyOpacity = 35, string? Press = null)
        {
            public static SavedSkin From(string name, KeyStyle style) => new SavedSkin(name, style.Gap, style.CornerRadius, style.BorderThickness,
                style.Fill.ToHex(), style.Border.ToHex(), style.HomeRowFill.ToHex(), style.HomeRowBorder.ToHex(),
                style.BorderFade, style.UnusedKeyOpacity, style.Press.ToHex());

            public KeyStyle ToStyle()
            {
                var d = KeyStyle.DEFAULT;
                return new KeyStyle(Gap, CornerRadius, BorderThickness,
                    colour(Fill, d.Fill), colour(Border, d.Border), colour(HomeRowFill, d.HomeRowFill), colour(HomeRowBorder, d.HomeRowBorder),
                    BorderFade, colour(Press, d.Press), UnusedKeyOpacity);
            }

            private static Colour4 colour(string? hex, Colour4 fallback) => Colour4.TryParseHex(hex ?? string.Empty, out var c) ? c : fallback;
        }
    }
}
