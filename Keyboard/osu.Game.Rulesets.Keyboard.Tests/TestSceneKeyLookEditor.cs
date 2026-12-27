// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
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
using osu.Game.Skinning;
using osu.Game.Tests.Visual;
using osuTK.Graphics;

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
            AddAssert("five sliders, four colours, home row toggle, no skin controls", () =>
                editor.ChildrenOfType<FormSliderBar<float>>().Count() == 5 && editor.ChildrenOfType<FormColour>().Count() == 5
                && editor.ChildrenOfType<FormCheckBox>().Count() == 1 && !editor.ChildrenOfType<KeySkinSettings>().Any()
                && !editor.ChildrenOfType<RoundedButton>().Any());
            AddStep("pick a red key colour", () => fill.Current.Value = Colour4.Red);
            AddUntilStep("the preview shows it at once", () => editor.Preview.Style.Fill.ToHex() == "#FF0000");
            AddStep("open the colour picker", () => fill.TriggerClick());
            AddUntilStep("it opens to the right of the sidebar", () =>
            {
                var picker = editor.ChildrenOfType<Popover>().SingleOrDefault();
                return picker?.PopoverAnchor.HasFlag(Anchor.x0) == true && fill.Expanded
                       && picker.ChildrenOfType<OsuColourPicker>().Single().ScreenSpaceDrawQuad.TopLeft.X >= fill.ScreenSpaceDrawQuad.TopRight.X;
            });
            AddStep("half opacity", () => editor.ChildrenOfType<Popover>().Single().ChildrenOfType<FormSliderBar<float>>().Single().Current.Value = 50);
            AddAssert("the colour is half see-through and still red", () => fill.Current.Value.R > 0.98f && fill.Current.Value.G < 0.02f && fill.Current.Value.B < 0.02f && System.Math.Abs(fill.Current.Value.A - 0.5f) < 0.01f);
            AddAssert("the palette offers the skin's combo colours", () =>
            {
                var combo = skin.GetConfig<GlobalSkinColours, IReadOnlyList<Color4>>(GlobalSkinColours.ComboColours)?.Value;
                return combo != null && combo.All(c => fill.Suggestions.Contains(((Colour4)c).Opacity(1)));
            });
        }

        [Resolved]
        private ISkinSource skin { get; set; } = null!;

        [Test]
        public void TestPressColourIsSavedAndUsed()
        {
            AddStep("green press colour, save as Green", () =>
            {
                config.SetValue(KeyboardRulesetSetting.KeyPressColour, "#00FF00");
                new KeySkins(config).SaveCurrent("Green");
            });
            AddUntilStep("the preview uses it", () => editor.Preview.Style.Press.ToHex() == "#00FF00");
            AddAssert("saved in the skin", () => new KeySkins(config).Get("Green")!.Press.ToHex() == "#00FF00");
            AddStep("back to Default", () => new KeySkins(config).Apply(KeySkins.DEFAULT_NAME));
            AddAssert("white again", () => KeyStyle.FromConfig(config).Press == Colour4.White);
            AddStep("delete Green", () => new KeySkins(config).Delete("Green"));
        }

        [Test]
        public void TestBigGapAndCornersKeepTheKeysRound()
        {
            AddStep("biggest gap and corners", () =>
            {
                config.SetValue(KeyboardRulesetSetting.KeyGap, 15f);
                config.SetValue(KeyboardRulesetSetting.KeyCornerRadius, 50f);
            });
            AddUntilStep("no corner is more than half a key side", () =>
            {
                var faces = editor.Preview.ChildrenOfType<KeyFace>().ToList();
                return faces.Count > 0 && faces.All(f => f.WantedCornerRadius == 50 && f.DrawWidth > 0
                                                         && f.CornerRadius <= System.Math.Min(f.DrawWidth, f.DrawHeight) / 2 + 0.01f);
            });
        }

        [Test]
        public void TestEffectsAreSavedInSkins()
        {
            AddStep("solid edge, bright unused keys, save as Glow", () =>
            {
                config.SetValue(KeyboardRulesetSetting.KeyBorderFade, 0f);
                config.SetValue(KeyboardRulesetSetting.UnusedKeyOpacity, 100f);
                new KeySkins(config).SaveCurrent("Glow");
            });
            AddAssert("effects saved", () => new KeySkins(config).Get("Glow") is { BorderFade: 0, UnusedKeyOpacity: 100 });
            AddStep("back to Default", () => new KeySkins(config).Apply(KeySkins.DEFAULT_NAME));
            AddAssert("default effects back", () => KeyStyle.FromConfig(config) == KeyStyle.DEFAULT);
            AddStep("delete Glow", () => new KeySkins(config).Delete("Glow"));
        }

        [Test]
        public void TestSkinSavedBeforeEffectsReadsWithDefaultEffects()
        {
            AddAssert("missing effects become the default ones", () =>
            {
                var saved = System.Text.Json.JsonSerializer.Deserialize<KeySkins.SavedSkin>(
                    "{\"Name\":\"Old\",\"Gap\":3,\"CornerRadius\":8,\"BorderThickness\":2,\"Fill\":\"#0000008C\",\"Border\":\"#FFFFFF40\",\"HomeRowFill\":\"#5A5650E6\",\"HomeRowBorder\":\"#FFFFFF40\"}");
                return saved!.ToStyle() == KeyStyle.DEFAULT;
            });
        }

        [Test]
        public void TestLeavingKeepsTheLook()
        {
            AddStep("pick a red key colour", () => fill.Current.Value = Colour4.Red);
            AddStep("exit", () => editor.Exit());
            AddUntilStep("left", () => !editor.IsCurrentScreen());
            AddAssert("the red look stays", () => config.GetColour(KeyboardRulesetSetting.KeyFillColour).ToHex() == "#FF0000");
            AddAssert("Default is not changed", () => new KeySkins(config).Get(KeySkins.DEFAULT_NAME) == KeyStyle.DEFAULT);
        }

        [Test]
        public void TestLeavingSavesTheChosenSkin()
        {
            AddStep("exit", () => editor.Exit());
            AddUntilStep("left", () => !editor.IsCurrentScreen());
            AddStep("make a skin called Mine and choose it", () =>
            {
                new KeySkins(config).SaveCurrent("Mine");
                config.SetValue(KeyboardRulesetSetting.SelectedKeySkin, "Mine");
            });
            AddStep("open the editor again", () => LoadScreen(editor = new KeyLookEditor(config)));
            AddUntilStep("open", () => editor.IsCurrentScreen() && editor.IsLoaded);
            AddStep("pick a red key colour", () => fill.Current.Value = Colour4.Red);
            AddStep("exit", () => editor.Exit());
            AddUntilStep("left", () => !editor.IsCurrentScreen());
            AddAssert("Mine is red now", () => new KeySkins(config).Get("Mine")!.Fill.ToHex() == "#FF0000");
        }
    }
}
