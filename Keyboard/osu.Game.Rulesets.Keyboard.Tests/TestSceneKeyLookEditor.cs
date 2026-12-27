// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.UserInterface;
using osu.Framework.Localisation;
using osu.Framework.Screens;
using osu.Framework.Testing;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Rulesets.Keyboard.Configuration;
using osu.Game.Rulesets.Keyboard.Localisation;
using osu.Game.Rulesets.Keyboard.UI;
using osu.Game.Skinning;
using osu.Game.Tests.Visual;
using osuTK.Graphics;
using osuTK.Input;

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
                foreach (string name in skins.Names.ToList())
                    skins.Delete(name);
                skins.Choose(KeySkins.DEFAULT_NAME);
                config.SetValue(KeyboardRulesetSetting.HighlightHomeRow, true);
            });
            AddStep("open the editor", () => LoadScreen(editor = new KeyLookEditor(config)));
            AddUntilStep("open", () => editor.IsCurrentScreen() && editor.IsLoaded);
        }

        [Test]
        public void TestControls()
        {
            AddAssert("five sliders, six colours, home row toggle", () =>
                editor.ChildrenOfType<FormSliderBar<float>>().Count() == 5 && editor.ChildrenOfType<FormColour>().Count() == 6
                && editor.ChildrenOfType<FormCheckBox>().Count() == 1);
            AddStep("pick a red key colour", () => fill.Current.Value = Colour4.Red);
            AddUntilStep("the preview shows it at once", () => editor.Preview.Style.Fill.ToHex() == "#FF0000");
            AddStep("open the colour picker", () => fill.TriggerClick());
            AddUntilStep("it opens to the left of the sidebar", () =>
            {
                var picker = editor.ChildrenOfType<Popover>().SingleOrDefault();
                return picker != null && fill.Expanded
                       && picker.ChildrenOfType<OsuColourPicker>().Single().ScreenSpaceDrawQuad.TopRight.X <= fill.ScreenSpaceDrawQuad.TopLeft.X;
            });
            AddAssert("the opacity slider is inside the popover", () =>
            {
                var popover = editor.ChildrenOfType<Popover>().Single();
                return popover.ChildrenOfType<FormSliderBar<float>>().Single().DrawWidth <= popover.ChildrenOfType<OsuColourPicker>().Single().DrawWidth + 1;
            });
            AddAssert("the picker and its palette are opaque", () => editor.ChildrenOfType<OsuColourPicker>().Single().Current.Value.A == 1 && fill.Suggestions.All(c => c.A == 1));
            AddStep("half opacity", () => editor.ChildrenOfType<Popover>().Single().ChildrenOfType<FormSliderBar<float>>().Single().Current.Value = 50);
            AddAssert("the colour is half see-through and still red", () => fill.Current.Value.R > 0.98f && fill.Current.Value.G < 0.02f && fill.Current.Value.B < 0.02f && System.Math.Abs(fill.Current.Value.A - 0.5f) < 0.01f);
            AddAssert("the palette offers the skin's combo colours", () =>
            {
                var combo = skin.GetConfig<GlobalSkinColours, IReadOnlyList<Color4>>(GlobalSkinColours.ComboColours)?.Value;
                return combo != null && combo.All(c => fill.Suggestions.Contains(((Colour4)c).Opacity(1f)));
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
                return faces.Count > 0 && faces.All(f => f.WantedCornerRadius >= 50 && f.DrawWidth > 0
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

        private KeySkins skins => new KeySkins(config);

        private string selected => config.Get<string>(KeyboardRulesetSetting.SelectedKeySkin);

        private void clickKey(KeyboardAction key) => AddStep($"click {key}", () => target(key).TriggerClick());

        private EditableKeyboard.KeyTarget target(KeyboardAction key) => editor.ChildrenOfType<EditableKeyboard.KeyTarget>().Single(t => t.Key.Action == key);

        private RoundedButton button(LocalisableString text) => editor.ChildrenOfType<RoundedButton>().Single(b => b.Text == text);

        private void reopen()
        {
            AddStep("exit", () => editor.Exit());
            AddUntilStep("left", () => !editor.IsCurrentScreen());
            AddStep("open the editor again", () => LoadScreen(editor = new KeyLookEditor(config)));
            AddUntilStep("open", () => editor.IsCurrentScreen() && editor.IsLoaded);
        }

        [Test]
        public void TestChangingABuiltInSkinMakesACopy()
        {
            AddAssert("Default can't be renamed or deleted", () => !editor.Rename.Enabled.Value && !editor.Delete.Enabled.Value);
            AddStep("pick a red key colour", () => fill.Current.Value = Colour4.Red);
            AddUntilStep("a copy is chosen", () => !KeySkins.IsBuiltIn(selected));
            AddAssert("the copy is red", () => skins.Get(selected)!.Fill.ToHex() == "#FF0000");
            AddAssert("Default is not changed", () => skins.Get(KeySkins.DEFAULT_NAME) == KeyStyle.DEFAULT);
            AddAssert("it can be renamed and deleted", () => editor.Rename.Enabled.Value && editor.Delete.Enabled.Value);
            AddStep("undo", () => editor.Undo.TriggerClick());
            AddAssert("back to Default with no copy", () => selected == KeySkins.DEFAULT_NAME && skins.Names.All(KeySkins.IsBuiltIn) && KeyStyle.FromConfig(config) == KeyStyle.DEFAULT);
            AddStep("redo", () => editor.Redo.TriggerClick());
            AddAssert("red again", () => !KeySkins.IsBuiltIn(selected) && skins.Get(selected)!.Fill.ToHex() == "#FF0000");
        }

        [Test]
        public void TestChangeRightBeforeLeavingIsSaved()
        {
            AddStep("change and exit at once", () =>
            {
                fill.Current.Value = Colour4.Red;
                editor.Exit();
            });
            AddAssert("saved in a copy", () => !KeySkins.IsBuiltIn(selected) && skins.Get(selected)!.Fill.ToHex() == "#FF0000");
        }

        [Test]
        public void TestDefaultChangedInAnEarlierVersionIsKept()
        {
            AddStep("exit", () => editor.Exit());
            AddUntilStep("left", () => !editor.IsCurrentScreen());
            AddStep("a changed look that is in no skin", () => config.SetValue(KeyboardRulesetSetting.KeyFillColour, "#00FF00"));
            AddStep("open the editor again", () => LoadScreen(editor = new KeyLookEditor(config)));
            AddUntilStep("it is a skin of its own now", () => !KeySkins.IsBuiltIn(selected) && skins.Get(selected)!.Fill.ToHex() == "#00FF00");
        }

        [Test]
        public void TestOneKeyGetsItsOwnColour()
        {
            clickKey(KeyboardAction.G);
            AddAssert("all normal keys are selected", () => editor.Scope == KeyLookScope.AllKeys && target(KeyboardAction.Q).Selected && !target(KeyboardAction.F).Selected);
            AddStep("this key only", () => button(KeyboardStrings.ScopeThisKey).TriggerClick());
            AddUntilStep("only G is selected", () => editor.ChildrenOfType<EditableKeyboard.KeyTarget>().Where(t => t.Selected).Select(t => t.Key.Action).SequenceEqual(new[] { KeyboardAction.G }));
            AddStep("make it red", () => fill.Current.Value = Colour4.Red);
            AddUntilStep("only G is red", () => editor.Preview.Style.FillOf(KeyboardAction.G, false).ToHex() == "#FF0000"
                                                && editor.Preview.Style.FillOf(KeyboardAction.H, false) == KeyStyle.DEFAULT.Fill);
            AddUntilStep("saved in the skin", () => skins.Get(selected)!.OwnColours?[KeyboardAction.G].Fill?.ToHex() == "#FF0000");
            reopen();
            clickKey(KeyboardAction.G);
            AddAssert("its own controls open at once, in red", () => editor.Scope == KeyLookScope.ThisKey && fill.Current.Value.ToHex() == "#FF0000");
            AddStep("revert", () => fill.SetDefault());
            AddUntilStep("G follows the others again", () => skins.Get(selected)!.OwnColours == null);
        }

        [Test]
        public void TestHomeRowKey()
        {
            clickKey(KeyboardAction.F);
            AddAssert("the home row is selected", () => editor.Scope == KeyLookScope.HomeRow && target(KeyboardAction.J).Selected && !target(KeyboardAction.G).Selected);
            clickKey(KeyboardAction.F);
            AddAssert("clicking again selects nothing", () => editor.SelectedKey == null && !editor.ChildrenOfType<EditableKeyboard.KeyTarget>().Any(t => t.Selected));
        }

        [Test]
        public void TestDeleteCanBeUndone()
        {
            AddStep("duplicate Default", () => button(KeyboardStrings.DuplicateKeySkin).TriggerClick());
            AddUntilStep("a copy is chosen", () => !KeySkins.IsBuiltIn(selected) && editor.Delete.Enabled.Value);
            AddStep("delete it", () => editor.Delete.TriggerClick());
            AddAssert("gone", () => selected == KeySkins.DEFAULT_NAME && skins.Names.All(KeySkins.IsBuiltIn));
            AddStep("undo", () => editor.Undo.TriggerClick());
            AddAssert("it is back and chosen", () => !KeySkins.IsBuiltIn(selected) && skins.Names.Contains(selected));
        }

        [Test]
        public void TestShareAndImport()
        {
            string code = string.Empty;
            AddStep("a skin with a key of its own", () =>
            {
                skins.Choose("*Sakura");
                config.SetValue(KeyboardRulesetSetting.KeyColours, KeyColourSet.ToText(new KeyColourSet { [KeyboardAction.G] = new KeyColours(Letter: Colour4.Red) }));
                skins.SaveAsNew("Benim");
                code = skins.Share("Benim", "Benim")!;
            });
            AddStep("import it", () => skins.Import(code));
            AddAssert("added next to the first one, looking the same", () => selected == "Benim 2" && skins.Get("Benim 2") == skins.Get("Benim"));

            foreach (string broken in new[] { "", "hello", "keybosu:", "keybosu:!!", "keybosu:e30=", "keybosu:bnVsbA==" })
                AddAssert($"\"{broken}\" is not a skin", () => skins.Import(broken) == null && selected == "Benim 2");

            AddStep("a skin with only a name", () => skins.Import("keybosu:" + System.Convert.ToBase64String("{\"Name\":\"Az\",\"Gap\":999,\"Keys\":{\"Nope\":null,\"G\":{\"Fill\":\"zz\"}}}"u8)));
            AddAssert("sizes stay within their limits", () => selected == "Az" && skins.Get("Az") is { Gap: 15, OwnColours: null });
        }

        [Test]
        public void TestHeldKeyLightsUp()
        {
            AddStep("hold G", () => InputManager.PressKey(Key.G));
            AddUntilStep("a key is lit", () => editor.ChildrenOfType<KeyPressHighlight>().Any(h => h.ChildrenOfType<KeyFace>().Any(f => f.IsPresent && f.Alpha > 0.9f)));
            AddStep("let go", () => InputManager.ReleaseKey(Key.G));
        }
    }
}
