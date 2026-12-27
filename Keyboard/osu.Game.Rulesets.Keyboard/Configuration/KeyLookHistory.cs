// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using System.Text.Json;
using osu.Game.Rulesets.Keyboard.UI;

namespace osu.Game.Rulesets.Keyboard.Configuration
{
    /// <summary>Everything the key look editor can change, as it was at one moment.</summary>
    public record KeyLookState(string Look, string Skins, string Selected, bool HomeRow)
    {
        public static KeyLookState Of(KeyboardRulesetConfigManager config) => new KeyLookState(
            JsonSerializer.Serialize(KeySkins.SavedSkin.From(string.Empty, KeyStyle.FromConfig(config))),
            config.Get<string>(KeyboardRulesetSetting.KeySkins),
            config.Get<string>(KeyboardRulesetSetting.SelectedKeySkin),
            config.Get<bool>(KeyboardRulesetSetting.HighlightHomeRow));

        public void Restore(KeyboardRulesetConfigManager config)
        {
            config.SetValue(KeyboardRulesetSetting.KeySkins, Skins);
            new KeySkins(config).Apply(JsonSerializer.Deserialize<KeySkins.SavedSkin>(Look)!.ToStyle());
            config.SetValue(KeyboardRulesetSetting.SelectedKeySkin, Selected);
            config.SetValue(KeyboardRulesetSetting.HighlightHomeRow, HomeRow);
        }
    }

    /// <summary>The steps undo and redo go through.</summary>
    public class KeyLookHistory
    {
        /// <summary>Changes to the look this close together (in ms), such as dragging a slider, are one step.</summary>
        public const double MERGE_TIME = 700;

        private const int max_steps = 100;

        private readonly List<KeyLookState> states = new List<KeyLookState>();
        private int index;
        private double? lastLookChange;

        public KeyLookHistory(KeyLookState start)
        {
            states.Add(start);
        }

        public KeyLookState Current => states[index];

        public bool CanUndo => index > 0;

        public bool CanRedo => index < states.Count - 1;

        public void Add(KeyLookState state, bool lookChange, double time)
        {
            if (lookChange && !CanRedo && time - lastLookChange < MERGE_TIME)
                states[index] = state;
            else
            {
                states.RemoveRange(index + 1, states.Count - index - 1);
                states.Add(state);

                if (states.Count > max_steps)
                    states.RemoveAt(0);

                index = states.Count - 1;
            }

            lastLookChange = lookChange ? time : null;
        }

        public KeyLookState Undo() => move(-1);

        public KeyLookState Redo() => move(1);

        private KeyLookState move(int by)
        {
            index += by;
            lastLookChange = null;
            return Current;
        }
    }
}
