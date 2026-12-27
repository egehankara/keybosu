// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using osu.Framework.Localisation;

namespace osu.Game.Rulesets.Keyboard.Localisation
{
    /// <summary>
    /// Every piece of text the ruleset shows. The language follows osu!lazer's own language setting and updates live.
    /// Translations live in <c>Resources/Localisation/&lt;language&gt;.ini</c> (one file per language, <c>key = text</c>);
    /// <c>en.ini</c> is the source, the others are synced with Crowdin. Anything missing falls back to English.
    /// </summary>
    public static class KeyboardStrings
    {
        // Settings
        public static LocalisableString KeyboardLayout => get(nameof(KeyboardLayout));
        public static LocalisableString KeyboardLayoutTooltip => tooltip(nameof(KeyboardLayoutTooltip));
        public static LocalisableString HighlightHomeRow => get(nameof(HighlightHomeRow));
        public static LocalisableString HighlightHomeRowTooltip => tooltip(nameof(HighlightHomeRowTooltip));
        public static LocalisableString ScreenCentre => get(nameof(ScreenCentre));
        public static LocalisableString ScreenCentreTooltip => tooltip(nameof(ScreenCentreTooltip));
        public static LocalisableString CentreWholeKeyboard => get(nameof(CentreWholeKeyboard));
        public static LocalisableString CentreSpaceBar => get(nameof(CentreSpaceBar));
        public static LocalisableString CentreBetweenIndexFingers => get(nameof(CentreBetweenIndexFingers));
        public static LocalisableString ShowJudgements => get(nameof(ShowJudgements));
        public static LocalisableString ShowJudgementsTooltip => tooltip(nameof(ShowJudgementsTooltip));
        public static LocalisableString ShowFollowPoints => get(nameof(ShowFollowPoints));
        public static LocalisableString ShowFollowPointsTooltip => tooltip(nameof(ShowFollowPointsTooltip));
        public static LocalisableString KeyGap => get(nameof(KeyGap));
        public static LocalisableString KeyGapTooltip => tooltip(nameof(KeyGapTooltip));
        public static LocalisableString KeyCornerRadius => get(nameof(KeyCornerRadius));
        public static LocalisableString KeyCornerRadiusTooltip => tooltip(nameof(KeyCornerRadiusTooltip));
        public static LocalisableString KeyBorderThickness => get(nameof(KeyBorderThickness));
        public static LocalisableString KeyBorderThicknessTooltip => tooltip(nameof(KeyBorderThicknessTooltip));
        public static LocalisableString KeyFillColour => get(nameof(KeyFillColour));
        public static LocalisableString KeyBorderColour => get(nameof(KeyBorderColour));
        public static LocalisableString HomeRowFillColour => get(nameof(HomeRowFillColour));
        public static LocalisableString HomeRowBorderColour => get(nameof(HomeRowBorderColour));
        public static LocalisableString HomeRowColourTooltip => tooltip(nameof(HomeRowColourTooltip));
        public static LocalisableString KeySkin => get(nameof(KeySkin));
        public static LocalisableString KeySkinNamePlaceholder => get(nameof(KeySkinNamePlaceholder));
        public static LocalisableString SaveKeySkin => get(nameof(SaveKeySkin));

        public static LocalisableString RenameKeySkin => get(nameof(RenameKeySkin));

        public static LocalisableString DeleteKeySkin => get(nameof(DeleteKeySkin));
        public static LocalisableString DefaultKeySkin => get(nameof(DefaultKeySkin));
        public static LocalisableString SectionKeyboard => get(nameof(SectionKeyboard));
        public static LocalisableString SectionKeyLook => get(nameof(SectionKeyLook));
        public static LocalisableString SectionGameplay => get(nameof(SectionGameplay));
        public static LocalisableString SectionSupport => get(nameof(SectionSupport));
        public static LocalisableString KeyLookEditor => get(nameof(KeyLookEditor));
        public static LocalisableString OpenKeyLookEditor => get(nameof(OpenKeyLookEditor));
        public static LocalisableString SectionShape => get(nameof(SectionShape));
        public static LocalisableString SectionColours => get(nameof(SectionColours));
        public static LocalisableString SectionEffects => get(nameof(SectionEffects));
        public static LocalisableString KeyBorderFade => get(nameof(KeyBorderFade));
        public static LocalisableString KeyBorderFadeTooltip => tooltip(nameof(KeyBorderFadeTooltip));
        public static LocalisableString KeyPressColour => get(nameof(KeyPressColour));
        public static LocalisableString KeyPressColourTooltip => get(nameof(KeyPressColourTooltip));
        public static LocalisableString ColourOpacity => get(nameof(ColourOpacity));
        public static LocalisableString UnusedKeyOpacity => get(nameof(UnusedKeyOpacity));
        public static LocalisableString UnusedKeyOpacityTooltip => tooltip(nameof(UnusedKeyOpacityTooltip));
        public static LocalisableString OpenKeyLookEditorTooltip => tooltip(nameof(OpenKeyLookEditorTooltip));
        public static LocalisableString KeySkinTooltip => tooltip(nameof(KeySkinTooltip));

        /// <summary>Appended to every setting's tooltip.</summary>
        public static LocalisableString AppliesNextMap => get(nameof(AppliesNextMap));

        public static LocalisableString CheckForUpdates => get(nameof(CheckForUpdates));
        public static LocalisableString CheckForUpdatesHint => get(nameof(CheckForUpdatesHint));
        public static LocalisableString ReportBug => get(nameof(ReportBug));
        public static LocalisableString ReportBugTooltip => get(nameof(ReportBugTooltip));
        public static LocalisableString GiveFeedback => get(nameof(GiveFeedback));
        public static LocalisableString GiveFeedbackTooltip => get(nameof(GiveFeedbackTooltip));
        public static LocalisableString StarNote => get(nameof(StarNote));
        public static LocalisableString OpenGitHub => get(nameof(OpenGitHub));


        // The key look editor
        public static LocalisableString KeySkinTypewriter => get(nameof(KeySkinTypewriter));
        public static LocalisableString KeySkinBeige => get(nameof(KeySkinBeige));
        public static LocalisableString KeySkinOutline => get(nameof(KeySkinOutline));
        public static LocalisableString KeySkinCopyName(string name) => new LocalisableString(new KeyboardLocalisedString(nameof(KeySkinCopyName)) { Argument = name });
        public static LocalisableString KeyLetterColour => get(nameof(KeyLetterColour));
        public static LocalisableString ScopeAllKeys => get(nameof(ScopeAllKeys));
        public static LocalisableString ScopeHomeRow => get(nameof(ScopeHomeRow));
        public static LocalisableString ScopeThisKey => get(nameof(ScopeThisKey));
        public static LocalisableString DuplicateKeySkin => get(nameof(DuplicateKeySkin));
        public static LocalisableString UndoKeyLook => get(nameof(UndoKeyLook));
        public static LocalisableString RedoKeyLook => get(nameof(RedoKeyLook));
        public static LocalisableString ImportKeySkin => get(nameof(ImportKeySkin));
        public static LocalisableString ImportKeySkinTooltip => get(nameof(ImportKeySkinTooltip));
        public static LocalisableString ShareKeySkin => get(nameof(ShareKeySkin));
        public static LocalisableString ShareKeySkinTooltip => get(nameof(ShareKeySkinTooltip));
        public static LocalisableString SelectKeyHint => get(nameof(SelectKeyHint));
        public static LocalisableString DeselectKeyHint => get(nameof(DeselectKeyHint));
        public static LocalisableString UnusedKeyHint => get(nameof(UnusedKeyHint));
        public static LocalisableString KeySkinCopied(string name) => new LocalisableString(new KeyboardLocalisedString(nameof(KeySkinCopied)) { Argument = name });
        public static LocalisableString KeySkinDeleted(string name) => new LocalisableString(new KeyboardLocalisedString(nameof(KeySkinDeleted)) { Argument = name });
        public static LocalisableString KeySkinCodeCopied => get(nameof(KeySkinCodeCopied));
        public static LocalisableString KeySkinCodeInvalid => get(nameof(KeySkinCodeInvalid));
        public static LocalisableString KeySkinAdded(string name) => new LocalisableString(new KeyboardLocalisedString(nameof(KeySkinAdded)) { Argument = name });

        /// <summary>The notification that a newer version is out.</summary>
        public static LocalisableString NewVersion(string version) => new LocalisableString(new KeyboardLocalisedString(nameof(NewVersion)) { Argument = version });

        // On the playfield
        public static LocalisableString KeySpace => get(nameof(KeySpace));
        public static LocalisableString HoldSpace => get(nameof(HoldSpace));

        // Mods
        public static LocalisableString ModOriginalDensityDescription => get(nameof(ModOriginalDensityDescription));
        public static LocalisableString ModEasyDescription => get(nameof(ModEasyDescription));
        public static LocalisableString ModHiddenDescription => get(nameof(ModHiddenDescription));
        public static LocalisableString ModMirrorDescription => get(nameof(ModMirrorDescription));
        public static LocalisableString ModLeftHandDescription => get(nameof(ModLeftHandDescription));
        public static LocalisableString ModRightHandDescription => get(nameof(ModRightHandDescription));
        public static LocalisableString ModHomeRowDescription => get(nameof(ModHomeRowDescription));
        public static LocalisableString ModExactKeysDescription => get(nameof(ModExactKeysDescription));

        // Key bindings panel
        public static LocalisableString KeyBindingsHint => get(nameof(KeyBindingsHint));

        /// <summary>Languages that have a translation file (lower-case culture names, e.g. "tr", "pt-br").</summary>
        public static IEnumerable<string> Languages => translations.Value.Keys;

        /// <summary>Every key English defines; every other language is expected to define the same ones.</summary>
        public static IEnumerable<string> AllKeys => translations.Value[english].Keys;

        /// <summary>The raw translation of a key in one language, or null. For tests.</summary>
        public static string? RawTranslation(string language, string key)
            => translations.Value.TryGetValue(language, out var texts) && texts.TryGetValue(key, out string? text) ? text : null;

        /// <summary>
        /// The text for <paramref name="key"/> in <paramref name="language"/> (a culture name such as "tr", "pt-BR" or "zh-Hant"),
        /// or English when there is no translation.
        /// </summary>
        public static string Translate(string key, string? language)
        {
            string? section = sectionFor(language);

            if (section != null && translations.Value[section].TryGetValue(key, out string? text))
                return text;

            return translations.Value[english].TryGetValue(key, out string? fallback) ? fallback : key;
        }

        /// <summary>Which translation file serves a culture name, or null if none does (English is then used).</summary>
        public static string? SectionFor(string? language) => sectionFor(language);

        private const string english = "en";

        // Culture names lazer may report that are spelled differently in the file names.
        private static readonly Dictionary<string, string> aliases = new Dictionary<string, string>
        {
            ["nb"] = "no",
            ["nn"] = "no",
            ["zh-tw"] = "zh-hant",
            ["zh-hk"] = "zh-hant",
            ["zh-hans"] = "zh",
            ["zh-cn"] = "zh",
        };

        private static string? sectionFor(string? language)
        {
            if (string.IsNullOrEmpty(language))
                return null;

            string name = language.ToLowerInvariant().Replace('_', '-');

            // Most specific first: "pt-br", then "pt".
            foreach (string candidate in new[] { name, name.Split('-')[0] })
            {
                string resolved = aliases.TryGetValue(candidate, out string? alias) ? alias : candidate;

                if (translations.Value.ContainsKey(resolved))
                    return resolved;
            }

            return null;
        }

        private static LocalisableString get(string key) => new LocalisableString(new KeyboardLocalisedString(key));

        private static LocalisableString tooltip(string key) => new LocalisableString(new KeyboardLocalisedString(key, nameof(AppliesNextMap)));

        private static readonly Lazy<Dictionary<string, Dictionary<string, string>>> translations = new Lazy<Dictionary<string, Dictionary<string, string>>>(load);

        private const string resource_folder = ".Resources.Localisation.";

        private static Dictionary<string, Dictionary<string, string>> load()
        {
            var assembly = typeof(KeyboardStrings).Assembly;
            var result = new Dictionary<string, Dictionary<string, string>>();

            foreach (string resource in assembly.GetManifestResourceNames())
            {
                int folder = resource.IndexOf(resource_folder, StringComparison.Ordinal);

                if (folder < 0 || !resource.EndsWith(".ini", StringComparison.Ordinal))
                    continue;

                // "osu.Game.Rulesets.Keyboard.Resources.Localisation.pt-br.ini" -> "pt-br"
                string language = resource[(folder + resource_folder.Length)..^".ini".Length].ToLowerInvariant().Replace('_', '-');

                using var stream = assembly.GetManifestResourceStream(resource)!;
                using var reader = new StreamReader(stream);

                result[language] = Parse(reader.ReadToEnd(), $"{language}.ini");
            }

            if (!result.ContainsKey(english))
                throw new InvalidOperationException("Resources/Localisation/en.ini is missing.");

            return result;
        }

        /// <summary>
        /// Reads one translation file: <c>key = text</c> lines; <c>;</c> (or <c>#</c>) starts a comment. Use <c>;</c>: Crowdin reads <c>#</c> lines as texts.
        /// Values may be wrapped in double quotes (Crowdin can export them that way).
        /// </summary>
        public static Dictionary<string, string> Parse(string text, string fileName = "a translation file")
        {
            var result = new Dictionary<string, string>();

            foreach (string rawLine in text.TrimStart('\uFEFF').Split('\n'))
            {
                string line = rawLine.Trim();

                if (line.Length == 0 || line.StartsWith('#') || line.StartsWith(';'))
                    continue;

                int equals = line.IndexOf('=');

                if (equals < 0)
                    throw new FormatException($"Bad line in {fileName}: \"{line}\"");

                string value = line[(equals + 1)..].Trim();

                if (value.Length >= 2 && value[0] == '"' && value[^1] == '"')
                    value = value[1..^1].Replace("\\\"", "\"");

                if (value.Length > 0)
                    result[line[..equals].Trim()] = value;
            }

            return result;
        }
    }

    /// <summary>
    /// A string that osu!framework re-resolves whenever the game's language changes.
    /// Several keys are joined with a space (used to append "applies next time" to tooltips).
    /// </summary>
    public class KeyboardLocalisedString : ILocalisableStringData
    {
        public IReadOnlyList<string> Keys { get; }

        /// <summary>What goes in the place of {0} in the text, if it has one.</summary>
        public string? Argument { get; init; }

        public KeyboardLocalisedString(params string[] keys)
        {
            Keys = keys;
        }

        public string GetLocalised(LocalisationParameters parameters)
            => resolve(parameters.Store?.EffectiveCulture.Name);

        public bool Equals(ILocalisableStringData? other) => other is KeyboardLocalisedString s && s.Keys.SequenceEqual(Keys) && s.Argument == Argument;

        public override string ToString() => resolve(null);

        private string resolve(string? language) => string.Join(" ", Keys.Select(k => KeyboardStrings.Translate(k, language))).Replace("{0}", Argument);
    }
}
