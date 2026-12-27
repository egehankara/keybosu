// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using osu.Framework.Graphics;
using osu.Framework.Localisation;
using osu.Game.Rulesets.Keyboard.Localisation;
using osu.Game.Rulesets.Keyboard.UI;

namespace osu.Game.Rulesets.Keyboard.Configuration
{
    /// <summary>
    /// Key looks the player saved under a name, so they can switch between them in one click.
    /// They are kept as JSON text in one setting.
    /// </summary>
    public class KeySkins
    {
        public const string DEFAULT_NAME = "Default";

        public const int MAX_NAME_LENGTH = 32;

        /// <summary>The start of a shared skin's code.</summary>
        private const string code_start = "keybosu:";

        /// <summary>
        /// The skins keybosu! comes with, which can't be changed or deleted. The names are what the settings remember; the
        /// player sees <see cref="DisplayName"/>. The star keeps them apart from skins the player names the same.
        /// </summary>
        private static readonly (string Name, KeyStyle Style)[] built_in =
        {
            (DEFAULT_NAME, KeyStyle.DEFAULT),
            ("*Sakura", look(4, 22, 3, 30, "3A1D2BE6", "FF9EC7B3", "8C3F62F2", "FFC2DBCC", "FFD1E3FF", "FFFFFFFF")),
            ("*Typewriter", look(7, 50, 5, 0, "17181AFF", "C9C2AFFF", "34302AFF", "E8DFC8FF", "FFE9A8FF", "F2EBDAFF")),
            ("*Beige", look(2, 10, 3, 90, "D9D1BDFF", "FFFFFFE6", "A9B0A6FF", "FFFFFFCC", "E0552DFF", "2B2A28FF")),
            ("*Outline", look(3, 14, 4, 0, "00000000", "6CC7FFCC", "6CC7FF26", "FFFFFFE6", "6CC7FFFF", "FFFFFFFF")),
        };

        private static KeyStyle look(float gap, float corners, float thickness, float fade, string fill, string border, string homeFill, string homeBorder, string press, string letter)
            => new KeyStyle(gap, corners, thickness, Colour4.FromHex(fill), Colour4.FromHex(border), Colour4.FromHex(homeFill), Colour4.FromHex(homeBorder),
                fade, Colour4.FromHex(press), LetterColour: Colour4.FromHex(letter));

        public static bool IsBuiltIn(string name) => built_in.Any(b => sameName(b.Name, name.Trim()));

        /// <summary>The name shown to the player: built-in skins are named in the game's language.</summary>
        public static LocalisableString DisplayName(string name) => name switch
        {
            DEFAULT_NAME => KeyboardStrings.DefaultKeySkin,
            "*Sakura" => "Sakura",
            "*Typewriter" => KeyboardStrings.KeySkinTypewriter,
            "*Beige" => KeyboardStrings.KeySkinBeige,
            "*Outline" => KeyboardStrings.KeySkinOutline,
            _ => name,
        };

        private readonly KeyboardRulesetConfigManager config;

        public KeySkins(KeyboardRulesetConfigManager config)
        {
            this.config = config;
        }

        /// <summary>Every skin name: the built-in ones, "Default" first, then the saved ones in the order they were first saved.</summary>
        public IReadOnlyList<string> Names => built_in.Select(b => b.Name).Concat(load().Select(s => s.Name)).ToList();

        /// <summary>The look saved under <paramref name="name"/>, or null if there is none.</summary>
        public KeyStyle? Get(string name)
        {
            foreach (var skin in built_in)
            {
                if (sameName(skin.Name, name))
                    return skin.Style;
            }

            return load().FirstOrDefault(s => sameName(s.Name, name))?.ToStyle();
        }

        /// <summary>Saves the current look under <paramref name="name"/>, replacing a skin with the same name. Returns the name used.</summary>
        public string? SaveCurrent(string name)
        {
            name = name.Trim();

            if (name.Length == 0 || IsBuiltIn(name))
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

            if (newName.Length == 0 || IsBuiltIn(newName) || IsBuiltIn(name))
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

        /// <summary>
        /// Saves a look that differs from the chosen skin's into that skin. A built-in skin can't be changed, so it is saved
        /// as a copy instead, which becomes the chosen skin. Returns the copy's name, or null if none was made.
        /// </summary>
        public string? KeepLook(LocalisationManager localisation)
        {
            string selected = config.Get<string>(KeyboardRulesetSetting.SelectedKeySkin);
            var saved = Get(selected);

            if (KeyStyle.FromConfig(config) == saved)
                return null;

            if (saved == null || IsBuiltIn(selected))
                return SaveAsNew(CopyName(selected, localisation));

            SaveCurrent(selected);
            return null;
        }

        /// <summary>What a copy of a skin is called in the game's language.</summary>
        public static string CopyName(string name, LocalisationManager localisation)
            => localisation.GetLocalisedString(KeyboardStrings.KeySkinCopyName(localisation.GetLocalisedString(DisplayName(name))));

        /// <summary>Makes <paramref name="name"/> the chosen skin and puts its look into the key look settings.</summary>
        public void Choose(string name)
        {
            if (Apply(name))
                config.SetValue(KeyboardRulesetSetting.SelectedKeySkin, name);
        }

        /// <summary>Saves the current look as a new skin and chooses it. A number is added if the name is taken. Returns the name used.</summary>
        public string SaveAsNew(string name)
        {
            string free = freeName(name);
            SaveCurrent(free);
            config.SetValue(KeyboardRulesetSetting.SelectedKeySkin, free);
            return free;
        }

        /// <summary>The skin as text to send to someone, with <paramref name="shownName"/> as its name.</summary>
        public string? Share(string name, string shownName)
        {
            var style = Get(name);
            return style == null ? null : code_start + Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(SavedSkin.From(shownName, style)));
        }

        /// <summary>Adds a skin from the text <see cref="Share"/> made and chooses it. Returns its name, or null if the text is not a skin.</summary>
        public string? Import(string? code)
        {
            code = code?.Trim();

            if (code == null || !code.StartsWith(code_start, StringComparison.Ordinal))
                return null;

            SavedSkin? skin;

            try
            {
                skin = JsonSerializer.Deserialize<SavedSkin>(Convert.FromBase64String(code[code_start.Length..]));
            }
            catch (Exception e) when (e is JsonException or FormatException)
            {
                return null;
            }

            if (skin == null || string.IsNullOrWhiteSpace(skin.Name))
                return null;

            // The settings keep sizes within their limits.
            Apply(skin.ToStyle());
            return SaveAsNew(skin.Name);
        }

        private string freeName(string name)
        {
            name = name.Trim();

            if (name.Length > MAX_NAME_LENGTH)
                name = name[..MAX_NAME_LENGTH].Trim();

            string free = name;
            for (int i = 2; Get(free) != null; i++)
                free = $"{name} {i}";

            return free;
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
            config.SetValue(KeyboardRulesetSetting.KeyLetterColour, style.Letter.ToHex());
            config.SetValue(KeyboardRulesetSetting.KeyColours, KeyColourSet.ToText(style.OwnColours));
        }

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
                       .Where(s => !string.IsNullOrWhiteSpace(s.Name) && !IsBuiltIn(s.Name))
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
                                float BorderFade = 68, float UnusedKeyOpacity = 35, string? Press = null, string? Letter = null,
                                Dictionary<string, KeyColourSet.Saved>? Keys = null)
        {
            public static SavedSkin From(string name, KeyStyle style) => new SavedSkin(name, style.Gap, style.CornerRadius, style.BorderThickness,
                style.Fill.ToHex(), style.Border.ToHex(), style.HomeRowFill.ToHex(), style.HomeRowBorder.ToHex(),
                style.BorderFade, style.UnusedKeyOpacity, style.Press.ToHex(), style.Letter.ToHex(), style.OwnColours?.ToSaved());

            public KeyStyle ToStyle()
            {
                var d = KeyStyle.DEFAULT;
                return new KeyStyle(Gap, CornerRadius, BorderThickness,
                    colour(Fill, d.Fill), colour(Border, d.Border), colour(HomeRowFill, d.HomeRowFill), colour(HomeRowBorder, d.HomeRowBorder),
                    BorderFade, colour(Press, d.Press), UnusedKeyOpacity, colour(Letter, d.Letter), KeyColourSet.From(Keys));
            }

            private static Colour4 colour(string? hex, Colour4 fallback) => Colour4.TryParseHex(hex ?? string.Empty, out var c) ? c : fallback;
        }
    }
}
