// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Scoring;

namespace osu.Game.Rulesets.Keyboard.Scoring
{
    /// <summary>The result of a note, which remembers when a neighbouring key was pressed: it is judged a moment later.</summary>
    public class KeyboardJudgementResult : JudgementResult
    {
        /// <summary>How late the neighbouring key was pressed, in ms (negative: early), or null if the note's own key was.</summary>
        public double? SlipOffset { get; set; }

        public KeyboardJudgementResult(HitObject hitObject, Judgement judgement)
            : base(hitObject, judgement)
        {
        }
    }

    /// <summary>osu!'s scoring. Only the timing statistics differ: they use the time of the press, also for a neighbouring key.</summary>
    public partial class KeyboardScoreProcessor : ScoreProcessor
    {
        public KeyboardScoreProcessor(Ruleset ruleset)
            : base(ruleset)
        {
        }

        protected override HitEvent CreateHitEvent(JudgementResult result)
        {
            var e = base.CreateHitEvent(result);

            return result is KeyboardJudgementResult { SlipOffset: double offset }
                ? new HitEvent(offset, e.GameplayRate, e.Result, e.HitObject, e.LastHitObject, e.Position)
                : e;
        }
    }
}
