// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Cursor;
using osu.Framework.Graphics.UserInterface;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Framework.Testing;
using osu.Game.Overlays;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Keyboard.Configuration;
using osu.Game.Rulesets.Keyboard.UI;
using osu.Game.Tests.Visual;

namespace osu.Game.Rulesets.Keyboard.Tests
{
    /// <summary>Loads the real settings section and checks it is built from osu!'s current (form-style) settings controls.</summary>
    public partial class TestSceneSettings : OsuTestScene
    {
        // The settings overlay provides this in the game; the new form controls take their colours from it.
        [Cached]
        private readonly OverlayColourProvider colourProvider = new OverlayColourProvider(OverlayColourScheme.Purple);

        private KeyboardSettingsSubsection section = null!;

        [Test]
        public void TestSettingsUseTheCurrentDesign()
        {
            AddStep("show settings", () => Child = new PopoverContainer
            {
                RelativeSizeAxes = Axes.Both,
                Child = section = new KeyboardSettingsSubsection(new KeyboardRuleset()) { Width = 0.4f },
            });
            AddUntilStep("loaded", () => section.IsLoaded);
            AddAssert("seven settings in osu!'s current settings style", () => section.ChildrenOfType<SettingsItemV2>().Count() == 7);
            AddAssert("colours are left to the editor", () => !section.ChildrenOfType<FormColour>().Any());
            AddAssert("a preview of the keyboard", () => section.ChildrenOfType<KeyboardPreview>().Count() == 1);
            AddAssert("a button opens the key look editor and feedback leads to the project", () =>
                section.ChildrenOfType<SettingsButtonV2>().Count() == 2 && KeyboardRuleset.PROJECT_URL == "https://github.com/egehankara/keybosu");
            AddAssert("only the skin list is shown", () =>
            {
                var skins = section.ChildrenOfType<KeySkinSettings>().Single();
                return skins.Dropdown.IsLoaded && !section.ChildrenOfType<FormTextBox>().Any();
            });
            AddAssert("layouts are listed most used first", () =>
                section.ChildrenOfType<FormEnumDropdown<KeyboardLayoutType>>().Single().Items.SequenceEqual(KeyboardLayout.BY_POPULARITY));
            AddAssert("settings are grouped under four titles", () => section.ChildrenOfType<OsuSpriteText>().Count(t => t.Font.Size == 18) == 4);
            AddAssert("no old-style settings left", () => !section.ChildrenOfType<SettingsCheckbox>().Any() && !section.ChildrenOfType<SettingsDropdown<KeyboardLayoutType>>().Any());
        }
    }
}
