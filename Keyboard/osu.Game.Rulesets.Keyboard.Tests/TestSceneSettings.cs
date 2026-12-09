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
            AddAssert("fifteen settings in osu!'s current settings style", () => section.ChildrenOfType<SettingsItemV2>().Count() == 15);
            AddAssert("four colour settings", () => section.ChildrenOfType<FormColour>().Count() == 4);
            AddAssert("a preview of the keyboard", () => section.ChildrenOfType<KeyboardPreview>().Count() == 1);
            AddAssert("feedback button is there and leads to the project", () =>
                section.ChildrenOfType<SettingsButtonV2>().Last().Enabled.Value && KeyboardRuleset.PROJECT_URL == "https://github.com/egehankara/keybosu");
            AddAssert("layouts are listed most used first", () =>
                section.ChildrenOfType<osu.Game.Graphics.UserInterfaceV2.FormEnumDropdown<KeyboardLayoutType>>().Single().Items.SequenceEqual(KeyboardLayout.BY_POPULARITY));
            AddStep("pick a red key colour", () => section.ChildrenOfType<FormColour>().First().Current.Value = Colour4.Red);
            AddUntilStep("the preview shows it at once", () => section.ChildrenOfType<KeyboardPreview>().Single().Style.Fill.ToHex() == "#FF0000");
            AddStep("open the colour picker", () => section.ChildrenOfType<FormColour>().First().TriggerClick());
            AddUntilStep("the picker is open", () => section.ChildrenOfType<FormColour>().First().Expanded);
            AddUntilStep("it opens to the right of the settings", () => this.ChildrenOfType<Popover>().Single().PopoverAnchor.HasFlag(Anchor.x0) &&
                this.ChildrenOfType<OsuColourPicker>().Single().ScreenSpaceDrawQuad.TopLeft.X >= section.ChildrenOfType<FormColour>().First().ScreenSpaceDrawQuad.TopRight.X);
            AddAssert("the rows below did not move", () => section.ChildrenOfType<FormColour>().First().DrawHeight < 60);
            AddAssert("settings are grouped under four titles", () => section.ChildrenOfType<OsuSpriteText>().Count(t => t.Font.Size == 18) == 4);
            AddStep("reset the key colour", () => section.ChildrenOfType<FormColour>().First().SetDefault());
            AddUntilStep("the preview is back to the default look", () => section.ChildrenOfType<KeyboardPreview>().Single().Style == KeyStyle.DEFAULT);
            AddStep("make the keys red again", () => section.ChildrenOfType<FormColour>().First().Current.Value = Colour4.Red);
            AddStep("save the look as Red", () =>
            {
                var skins = section.ChildrenOfType<KeySkinSettings>().Single();
                skins.NameBox.Current.Value = "Red";
                skins.SaveButton.TriggerClick();
            });
            AddAssert("Red is listed and chosen", () =>
            {
                var skins = section.ChildrenOfType<KeySkinSettings>().Single();
                return skins.Dropdown.Items.Contains("Red") && skins.Dropdown.Current.Value == "Red" && skins.DeleteButton.Enabled.Value;
            });
            AddStep("choose Default", () => section.ChildrenOfType<KeySkinSettings>().Single().Dropdown.Current.Value = KeySkins.DEFAULT_NAME);
            AddUntilStep("the default look is back", () => section.ChildrenOfType<KeyboardPreview>().Single().Style == KeyStyle.DEFAULT);
            AddStep("choose Red", () => section.ChildrenOfType<KeySkinSettings>().Single().Dropdown.Current.Value = "Red");
            AddUntilStep("the red look is back", () => section.ChildrenOfType<KeyboardPreview>().Single().Style.Fill.ToHex() == "#FF0000");
            AddStep("delete Red", () => section.ChildrenOfType<KeySkinSettings>().Single().DeleteButton.TriggerClick());
            AddAssert("only Default is left", () => section.ChildrenOfType<KeySkinSettings>().Single().Dropdown.Items.SequenceEqual(new[] { KeySkins.DEFAULT_NAME }));
            AddStep("reset the key colour", () => section.ChildrenOfType<FormColour>().First().SetDefault());
            AddAssert("no old-style settings left", () => !section.ChildrenOfType<SettingsCheckbox>().Any() && !section.ChildrenOfType<SettingsDropdown<KeyboardLayoutType>>().Any());
        }
    }
}
