// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using osu.Framework.Graphics;

namespace osu.Game.Rulesets.Keyboard.UI
{
    /// <summary>The colours one key has of its own. Null: the same as the other keys.</summary>
    public record KeyColours(Colour4? Fill = null, Colour4? Border = null, Colour4? Letter = null);

    /// <summary>The keys that have colours of their own. Two sets with the same colours are equal.</summary>
    public class KeyColourSet : Dictionary<KeyboardAction, KeyColours>
    {
        /// <summary>The colours of one key as they are saved: #RRGGBBAA text.</summary>
        public record Saved(string? Fill = null, string? Border = null, string? Letter = null);

        /// <summary>Reads saved colours, leaving out anything that is not a key or a colour. Null when nothing is left.</summary>
        public static KeyColourSet? From(IReadOnlyDictionary<string, Saved>? saved)
        {
            var set = new KeyColourSet();

            foreach (var (name, c) in saved ?? new Dictionary<string, Saved>())
            {
                if (c == null || !Enum.TryParse<KeyboardAction>(name, out var action) || !Enum.IsDefined(action))
                    continue;

                var colours = new KeyColours(parse(c.Fill), parse(c.Border), parse(c.Letter));

                if (colours != new KeyColours())
                    set[action] = colours;
            }

            return set.Count > 0 ? set : null;
        }

        public Dictionary<string, Saved> ToSaved()
            => this.OrderBy(k => k.Key).ToDictionary(k => k.Key.ToString(), k => new Saved(k.Value.Fill?.ToHex(), k.Value.Border?.ToHex(), k.Value.Letter?.ToHex()));

        /// <summary>Reads the text of the setting. Broken text is no colours.</summary>
        public static KeyColourSet? Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            try
            {
                return From(JsonSerializer.Deserialize<Dictionary<string, Saved>>(json));
            }
            catch (JsonException)
            {
                return null;
            }
        }

        public static string ToText(KeyColourSet? set) => set == null || set.Count == 0 ? string.Empty : JsonSerializer.Serialize(set.ToSaved());

        private static Colour4? parse(string? hex) => Colour4.TryParseHex(hex ?? string.Empty, out var colour) ? colour : null;

        public override bool Equals(object? obj)
            => obj is KeyColourSet other && other.Count == Count && this.All(k => other.TryGetValue(k.Key, out var c) && c == k.Value);

        public override int GetHashCode() => Count;
    }
}
