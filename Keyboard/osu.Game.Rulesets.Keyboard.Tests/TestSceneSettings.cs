// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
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
            AddStep("show settings", () => Child = section = new KeyboardSettingsSubsection(new KeyboardRuleset()));
            AddUntilStep("loaded", () => section.IsLoaded);
            AddAssert("thirteen settings in osu!'s current settings style", () => section.ChildrenOfType<SettingsItemV2>().Count() == 13);
            AddAssert("four colour settings", () => section.ChildrenOfType<FormColour>().Count() == 4);
            AddAssert("a preview of the keyboard", () => section.ChildrenOfType<KeyboardPreview>().Count() == 1);
            AddAssert("feedback button is there and leads to the project", () =>
                section.ChildrenOfType<SettingsButtonV2>().Single().Enabled.Value && KeyboardRuleset.PROJECT_URL == "https://github.com/egehankara/keybosu");
            AddAssert("layouts are listed most used first", () =>
                section.ChildrenOfType<osu.Game.Graphics.UserInterfaceV2.FormEnumDropdown<KeyboardLayoutType>>().Single().Items.SequenceEqual(KeyboardLayout.BY_POPULARITY));
            AddStep("pick a red key colour", () => section.ChildrenOfType<FormColour>().First().Current.Value = Colour4.Red);
            AddUntilStep("the preview shows it at once", () => section.ChildrenOfType<KeyboardPreview>().Single().Style.Fill.ToHex() == "#FF0000");
                        AddStep("open the colour picker", () => section.ChildrenOfType<FormColour>().First().TriggerClick());
            AddAssert("the picker is open", () => section.ChildrenOfType<FormColour>().First().Expanded);
            AddStep("reset the key colour", () => section.ChildrenOfType<FormColour>().First().SetDefault());
            AddUntilStep("the preview is back to the default look", () => section.ChildrenOfType<KeyboardPreview>().Single().Style == KeyStyle.DEFAULT);
            AddAssert("no old-style settings left", () => !section.ChildrenOfType<SettingsCheckbox>().Any() && !section.ChildrenOfType<SettingsDropdown<KeyboardLayoutType>>().Any());
        }
    }
}
