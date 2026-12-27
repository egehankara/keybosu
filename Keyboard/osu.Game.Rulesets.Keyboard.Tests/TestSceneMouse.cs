// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using NUnit.Framework;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Game.Beatmaps;
using osu.Game.Graphics.Cursor;
using osu.Game.Rulesets.Keyboard.Objects;
using osu.Game.Tests.Visual;
using osuTK.Input;

namespace osu.Game.Rulesets.Keyboard.Tests
{
    /// <summary>The mouse has no part in the game: during play osu!'s menu cursor is off, so a click neither shows nor sounds.</summary>
    [TestFixture]
    public partial class TestSceneMouse : PlayerTestScene
    {
        protected override Ruleset CreatePlayerRuleset() => new KeyboardRuleset();

        protected override TestPlayer CreatePlayer(Ruleset ruleset) => new TestPlayer(allowPause: true, showResults: false);

        protected override IBeatmap CreateBeatmap(RulesetInfo ruleset) => new Beatmap<KeyboardHitObject>
        {
            BeatmapInfo = new BeatmapInfo { Ruleset = ruleset, Difficulty = new BeatmapDifficulty() },
            HitObjects =
            {
                new KeyboardHitObject { Key = KeyboardAction.H, StartTime = 1000 },
                new KeyboardHitObject { Key = KeyboardAction.H, StartTime = 600000 },
            },
        };

        /// <summary>The cursor osu! shows for what is under the mouse, chosen as osu!'s GlobalCursorDisplay does; null is the menu cursor.</summary>
        private IProvideCursor? cursorProvider => InputManager.HoveredDrawables.OfType<IProvideCursor>().FirstOrDefault(p => p.ProvidingUserCursor && p is not GlobalCursorDisplay);

        [Test]
        public void TestMenuCursorIsOffDuringPlayAndBackWhenPaused()
        {
            AddStep("click in the middle of the keyboard", () =>
            {
                InputManager.MoveMouseTo(Player.DrawableRuleset.Playfield);
                InputManager.Click(MouseButton.Left);
            });
            AddUntilStep("the game's own cursor is used", () => cursorProvider == Player.DrawableRuleset);
            AddAssert("and it draws nothing", () => Player.DrawableRuleset.Cursor!.ActiveCursor.DrawWidth == 0);
            AddUntilStep("pause", () => Player.Pause());
            AddUntilStep("menu cursor for the pause menu", () => Player.GameplayClockContainer.IsPaused.Value && cursorProvider == null);
        }
    }
}
