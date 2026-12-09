// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.UserInterface;
using osu.Framework.Screens;
using osu.Framework.Testing;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Rulesets.Keyboard.Configuration;
using osu.Game.Rulesets.Keyboard.UI;
using osu.Game.Tests.Visual;

namespace osu.Game.Rulesets.Keyboard.Tests
{
    public partial class TestSceneKeyLookEditor : ScreenTestScene
    {
        [Resolved]
        private IRulesetConfigCache configCache { get; set; } = null!;

        private KeyboardRulesetConfigManager config = null!;
        private KeyLookEditor editor = null!;

        private FormColour fill => editor.ChildrenOfType<FormColour>().First();

        [SetUpSteps]
        public override void SetUpSteps()
        {
            base.SetUpSteps();
            AddStep("start from the default look", () =>
            {
                config = (KeyboardRulesetConfigManager)configCache.GetConfigFor(new KeyboardRuleset())!;
                var skins = new KeySkins(config);
                foreach (string name in skins.Names.Skip(1).ToList())
                    skins.Delete(name);
                config.SetValue(KeyboardRulesetSetting.SelectedKeySkin, KeySkins.DEFAULT_NAME);
                skins.Apply(KeyStyle.DEFAULT);
            });
            AddStep("open the editor", () => LoadScreen(editor = new KeyLookEditor(config)));
            AddUntilStep("open", () => editor.IsCurrentScreen() && editor.IsLoaded);
        }

        [Test]
        public void TestControls()
        {
            AddAssert("three sliders and four colours", () =>
                editor.ChildrenOfType<FormSliderBar<float>>().Count() == 3 && editor.ChildrenOfType<FormColour>().Count() == 4);
            AddStep("pick a red key colour", () => fill.Current.Value = Colour4.Red);
            AddUntilStep("the preview shows it at once", () => editor.Preview.Style.Fill.ToHex() == "#FF0000");
            AddAssert("it is marked unsaved", () => editor.HasUnsavedChanges);
            AddStep("open the colour picker", () => fill.TriggerClick());
            AddUntilStep("it opens to the right of the sidebar", () =>
            {
                var picker = editor.ChildrenOfType<Popover>().SingleOrDefault();
                return picker?.PopoverAnchor.HasFlag(Anchor.x0) == true && fill.Expanded
                       && picker.ChildrenOfType<OsuColourPicker>().Single().ScreenSpaceDrawQuad.TopLeft.X >= fill.ScreenSpaceDrawQuad.TopRight.X;
            });
            AddStep("reset to default", () => editor.ResetButton.TriggerClick());
            AddUntilStep("the default look is back", () => editor.Preview.Style == KeyStyle.DEFAULT);
        }

        [Test]
        public void TestLeavingWithoutSavingPutsTheLookBack()
        {
            AddStep("pick a red key colour", () => fill.Current.Value = Colour4.Red);
            AddStep("exit", () => editor.Exit());
            AddUntilStep("left", () => !editor.IsCurrentScreen());
            AddAssert("the default look is back", () => KeyStyle.FromConfig(config) == KeyStyle.DEFAULT);
        }

        [Test]
        public void TestSavingKeepsTheLook()
        {
            AddStep("pick a red key colour", () => fill.Current.Value = Colour4.Red);
            AddStep("save", () => editor.SaveButton.TriggerClick());
            AddAssert("nothing unsaved", () => !editor.HasUnsavedChanges);
            AddStep("exit", () => editor.Exit());
            AddUntilStep("left", () => !editor.IsCurrentScreen());
            AddAssert("the red look stays", () => config.GetColour(KeyboardRulesetSetting.KeyFillColour).ToHex() == "#FF0000");
        }

        [Test]
        public void TestHomeRowToggleIsInTheEditor()
        {
            AddAssert("there is a home row checkbox", () => editor.ChildrenOfType<FormCheckBox>().Count() == 1);
        }

        [Test]
        public void TestSkins()
        {
            AddStep("make the keys red", () => fill.Current.Value = Colour4.Red);
            AddStep("save the look as Red", () =>
            {
                editor.SkinSettings.NameBox.Current.Value = "Red";
                editor.SkinSettings.SaveButton.TriggerClick();
            });
            AddAssert("Red is listed and chosen", () =>
                editor.SkinSettings.Dropdown.Items.Contains("Red") && editor.SkinSettings.Dropdown.Current.Value == "Red" && editor.SkinSettings.DeleteButton.Enabled.Value);
            AddStep("choose Default", () => editor.SkinSettings.Dropdown.Current.Value = KeySkins.DEFAULT_NAME);
            AddUntilStep("the default look is back", () => editor.Preview.Style == KeyStyle.DEFAULT);
            AddStep("choose Red", () => editor.SkinSettings.Dropdown.Current.Value = "Red");
            AddUntilStep("the red look is back", () => editor.Preview.Style.Fill.ToHex() == "#FF0000");
            AddStep("rename Red to Kırmızı", () =>
            {
                editor.SkinSettings.NameBox.Current.Value = "Kırmızı";
                editor.SkinSettings.RenameButton.TriggerClick();
            });
            AddAssert("only the new name is listed and chosen", () =>
                editor.SkinSettings.Dropdown.Items.SequenceEqual(new[] { KeySkins.DEFAULT_NAME, "Kırmızı" }) && editor.SkinSettings.Dropdown.Current.Value == "Kırmızı");
            AddAssert("the look stays red", () => editor.Preview.Style.Fill.ToHex() == "#FF0000");
            AddStep("delete Red", () => editor.SkinSettings.DeleteButton.TriggerClick());
            AddAssert("only Default is left", () => editor.SkinSettings.Dropdown.Items.SequenceEqual(new[] { KeySkins.DEFAULT_NAME }));
        }
    }
}
