// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using osu.Framework.Input.Bindings;
using osu.Game.Beatmaps;
using osu.Game.Replays;
using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Keyboard.Mods;
using osu.Game.Rulesets.Keyboard.Objects;
using osu.Game.Rulesets.Keyboard.Replays;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Replays;
using osu.Game.Rulesets.Scoring;
using osu.Game.Scoring;
using osu.Game.Tests.Visual;

namespace osu.Game.Rulesets.Keyboard.Tests
{
    /// <summary>
    /// Pressing a key next to the note's key counts one step lower. Played from replays, so every press is exactly on time.
    /// </summary>
    [TestFixture]
    public partial class TestSceneNeighbourKeys : PlayerTestScene
    {
        private const double due = 2000;

        private readonly List<JudgementResult> results = new List<JudgementResult>();

        private (KeyboardAction key, double time)[] notes = null!;
        private (KeyboardAction key, double time)[] presses = null!;

        protected override bool HasCustomSteps => true;

        protected override TestPlayer CreatePlayer(Ruleset ruleset) => new ReplayingPlayer(presses);

        protected override Ruleset CreatePlayerRuleset() => new KeyboardRuleset();

        // Accuracy 5: Great within 49.5 ms, Ok within 99.5, Meh within 149.5.
        protected override IBeatmap CreateBeatmap(RulesetInfo ruleset)
        {
            var beatmap = new Beatmap<KeyboardHitObject>
            {
                BeatmapInfo = new BeatmapInfo { Ruleset = ruleset, Difficulty = new BeatmapDifficulty { OverallDifficulty = 5 } },
            };
            beatmap.HitObjects.AddRange(notes.Select(n => new KeyboardHitObject { Key = n.key, StartTime = n.time }));
            return beatmap;
        }

        /// <summary>Plays the notes with the given presses and checks each note's result, in the order of the notes.</summary>
        private void play((KeyboardAction key, double time)[] notes, (KeyboardAction key, double time)[] presses, HitResult[] expected, params Mod[] mods)
        {
            AddStep("load player", () =>
            {
                this.notes = notes;
                this.presses = presses;
                results.Clear();
                LoadPlayer(mods);
            });
            AddUntilStep("player loaded", () => Player.IsLoaded && Player.Alpha == 1);
            AddStep("track judgements", () => Player.ScoreProcessor.NewJudgement += r => results.Add(r));
            AddUntilStep("everything judged", () => results.Count == notes.Length);
            AddAssert("results", () => notes.Select(n => results.Single(r => ((KeyboardHitObject)r.HitObject).Key == n.key).Type), () => Is.EqualTo(expected));
        }

        [TestCase(0, HitResult.Ok)]
        [TestCase(-80, HitResult.Meh)]
        [TestCase(80, HitResult.Meh)]
        [TestCase(-130, HitResult.Miss)]
        [TestCase(130, HitResult.Miss)]
        public void TestNeighbourCountsOneStepLower(double offset, HitResult expected)
            => play(new[] { (KeyboardAction.W, due) }, new[] { (KeyboardAction.E, due + offset) }, new[] { expected });

        [Test]
        public void TestKeyFurtherAwayDoesNothing()
            => play(new[] { (KeyboardAction.W, due) }, new[] { (KeyboardAction.R, due) }, new[] { HitResult.Miss });

        [Test]
        public void TestExactKeysTurnsNeighboursOff()
            => play(new[] { (KeyboardAction.W, due) }, new[] { (KeyboardAction.E, due) }, new[] { HitResult.Miss }, new KeyboardModExactKeys());

        [Test]
        public void TestNeighbourPressedTooEarlyCanStillBeCorrected()
            => play(new[] { (KeyboardAction.W, due) }, new[] { (KeyboardAction.E, due - 130), (KeyboardAction.W, due) }, new[] { HitResult.Great });

        [Test]
        public void TestOwnNoteComesBeforeANeighbours()
            => play(new[] { (KeyboardAction.W, due), (KeyboardAction.E, due + 60) },
                new[] { (KeyboardAction.E, due + 20), (KeyboardAction.W, due + 40) },
                new[] { HitResult.Great, HitResult.Great });

        [Test]
        public void TestSlipOntoTheNextNotesKeyDoesNotMissThatNote()
            => play(new[] { (KeyboardAction.W, due), (KeyboardAction.E, due + 300) },
                new[] { (KeyboardAction.E, due), (KeyboardAction.E, due + 300) },
                new[] { HitResult.Ok, HitResult.Great });

        [Test]
        public void TestTheClosestNoteInTimeIsHit()
            => play(new[] { (KeyboardAction.W, due), (KeyboardAction.D, due + 90) },
                new[] { (KeyboardAction.E, due + 80) },
                new[] { HitResult.Miss, HitResult.Ok });

        [TestCase(0, HitResult.Great)]
        [TestCase(-80, HitResult.Ok)]
        public void TestTouchingBothKeysCountsAsTheRightKey(double offset, HitResult expected)
            => play(new[] { (KeyboardAction.W, due) }, new[] { (KeyboardAction.E, due + offset), (KeyboardAction.W, due + offset + 15) }, new[] { expected });

        [Test]
        public void TestPressingTheRightKeyLaterDoesNotUndoTheSlip()
            => play(new[] { (KeyboardAction.W, due) }, new[] { (KeyboardAction.E, due - 40), (KeyboardAction.W, due + 10) }, new[] { HitResult.Ok });

        [Test]
        public void TestCorrectingASlipLeavesTheNextNotesAlone()
            => play(new[] { (KeyboardAction.W, due), (KeyboardAction.Q, due + 140) },
                new[] { (KeyboardAction.E, due), (KeyboardAction.W, due + 60), (KeyboardAction.Q, due + 140) },
                new[] { HitResult.Ok, HitResult.Great });

        [Test]
        public void TestBrushingAKeyDoesNotMissItsNextNote()
        {
            play(new[] { (KeyboardAction.W, due), (KeyboardAction.E, due + 300) },
                new[] { (KeyboardAction.W, due), (KeyboardAction.E, due + 15), (KeyboardAction.E, due + 300) },
                new[] { HitResult.Great, HitResult.Great });
        }

        [Test]
        public void TestBrushingAKeyLeavesTheNextNoteAlone()
            => play(new[] { (KeyboardAction.W, due), (KeyboardAction.D, due + 90) },
                new[] { (KeyboardAction.W, due), (KeyboardAction.E, due + 15), (KeyboardAction.D, due + 90) },
                new[] { HitResult.Great, HitResult.Great });

        [Test]
        public void TestSlipOnTheSecondNoteOfAChordStillCounts()
            => play(new[] { (KeyboardAction.W, due), (KeyboardAction.R, due) },
                new[] { (KeyboardAction.W, due), (KeyboardAction.E, due + 15) },
                new[] { HitResult.Great, HitResult.Ok });

        [Test]
        public void TestSlipKeepsTheTimeOfThePress()
        {
            play(new[] { (KeyboardAction.W, due) }, new[] { (KeyboardAction.E, due - 20) }, new[] { HitResult.Ok });
            AddAssert("20 ms early in the statistics", () => Player.ScoreProcessor.HitEvents.Single().TimeOffset, () => Is.EqualTo(-20).Within(1));
        }

        /// <summary>Space touches the bottom row, but is only for spinners.</summary>
        [Test]
        public void TestSpaceIsNoNeighbour()
            => play(new[] { (KeyboardAction.V, due) }, new[] { (KeyboardAction.Space, due) }, new[] { HitResult.Miss });

        /// <summary>The number row touches the top row, but is not part of the game.</summary>
        [Test]
        public void TestNumbersDoNothing()
        {
            var numbers = Enumerable.Range((int)InputKey.Number0, 10).Concat(Enumerable.Range((int)InputKey.Keypad0, 10)).Select(k => (InputKey)k);
            Assert.That(new KeyboardRuleset().GetDefaultKeyBindings().SelectMany(b => b.KeyCombination.Keys), Has.None.AnyOf(numbers.Cast<object>().ToArray()));
        }

        /// <summary>Presses exactly the given keys, each for 10 ms.</summary>
        private partial class ReplayingPlayer : TestPlayer
        {
            private readonly (KeyboardAction key, double time)[] presses;

            public ReplayingPlayer((KeyboardAction key, double time)[] presses)
            {
                this.presses = presses;
            }

            protected override void PrepareReplay()
            {
                var frames = new List<ReplayFrame> { new KeyboardReplayFrame() };

                foreach (var (key, time) in presses)
                {
                    frames.Add(new KeyboardReplayFrame(new[] { key }) { Time = time });
                    frames.Add(new KeyboardReplayFrame { Time = time + 10 });
                }

                DrawableRuleset.SetReplayScore(new Score { Replay = new Replay { Frames = frames } });
            }
        }
    }
}
