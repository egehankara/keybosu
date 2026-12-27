// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;
using osu.Game.Rulesets.Keyboard.Localisation;
using osu.Game.Rulesets.Mods;

namespace osu.Game.Rulesets.Keyboard.Mods
{
    /// <summary>Only a note's own key hits it: pressing a key next to it does nothing.</summary>
    public class KeyboardModExactKeys : Mod
    {
        public override string Name => "Exact Keys";

        public override string Acronym => "EK";

        public override LocalisableString Description => KeyboardStrings.ModExactKeysDescription;

        public override ModType Type => ModType.DifficultyIncrease;
    }
}
