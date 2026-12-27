// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Keyboard.Scoring;
using osu.Game.Rulesets.Keyboard.UI;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Scoring;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Keyboard.Objects.Drawables
{
    /// <summary>
    /// A square that grows inside its key. Press the key at the moment it fills the cell.
    /// </summary>
    public partial class DrawableKeyboardHitObject : DrawableHitObject<KeyboardHitObject>, IKeyBindingHandler<KeyboardAction>
    {
        private Container fill = null!;

        /// <summary>The coloured face of the square.</summary>
        private Box face = null!;

        /// <summary>White over the square, brightest at the exact moment to press.</summary>
        private Box glow = null!;

        /// <summary>How long before the note is due the square starts to brighten, in ms.</summary>
        public const double GLOW_LEAD_IN = 250;

        /// <summary>How bright the square gets at the exact moment (white over its colour).</summary>
        public const float GLOW_PEAK = 0.75f;

        public const float FILL_ALPHA = 0.85f;

        /// <summary>How see-through the square is once it is too late for anything but a Meh.</summary>
        public const float LATE_ALPHA = 0.35f;

        public float GlowAlpha => glow.Alpha;

        public float FillAlpha => fill.Alpha;

        protected override double InitialLifetimeOffset => HitObject.AppearOffset;

        public DrawableKeyboardHitObject(KeyboardHitObject hitObject)
            : base(hitObject)
        {
            Origin = Anchor.Centre;
        }

        [Resolved]
        private KeyboardPlayfield playfield { get; set; } = null!;

        [BackgroundDependencyLoader]
        private void load()
        {
            // Where this note lives depends on the keyboard shape chosen in settings, which the playfield knows.
            var layout = playfield.Layout;
            var key = layout[HitObject.Key];

            // Absolute positions in the playfield's fixed keyboard space (not fractions), so effects that move notes
            // by pixels - like lazer's fail animation - move them a sensible distance.
            Size = new Vector2(KeyboardPlayfield.KEY_SIZE);
            Position = key.Centre * KeyboardPlayfield.KEY_SIZE;

            AddInternal(new Container
            {
                RelativeSizeAxes = Axes.Both,
                Padding = new MarginPadding(playfield.Style.CellPadding),
                Child = fill = new KeyFace
                {
                    RelativeSizeAxes = Axes.Both,
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre,
                    WantedCornerRadius = playfield.Style.CornerRadius,
                    Alpha = FILL_ALPHA,
                    Children = new Drawable[]
                    {
                        face = new Box { RelativeSizeAxes = Axes.Both },
                        glow = new Box
                        {
                            RelativeSizeAxes = Axes.Both,
                            Colour = Colour4.White,
                            Alpha = 0,
                        },
                    },
                }
            });
        }

        /// <summary>The colour the square is drawn in.</summary>
        public Colour4 NoteColour => face.Colour.TopLeft.SRGB;

        protected override void Update()
        {
            base.Update();

            // lazer keeps AccentColour set to the combo colour: from the map if "Beatmap colours" is on, otherwise from
            // the skin's skin.ini, and updates it when the skin changes. Read it every frame until the note is judged
            // (after that the hit / miss animation owns the colour).
            if (!Judged)
                face.Colour = AccentColour.Value;
        }

        protected override void UpdateInitialTransforms()
        {
            base.UpdateInitialTransforms();

            this.FadeInFromZero(150);
            // Constant growth speed: a note that has to appear late starts part-way full.
            fill.ScaleTo(Math.Max(0.02f, HitObject.InitialFill)).ScaleTo(1f, HitObject.AppearOffset);

            // Show the exact moment with the square itself. "Full" is hard to judge by size alone (the last few percent of
            // growth barely show), so the square also brightens towards the moment, faster and faster, and is brightest
            // exactly when the note is due. It can be read ahead, which matters: reacting to a signal at the moment itself
            // would always be late. Once the Great window is over the glow is gone and the square fades, down to
            // see-through by the end of the Ok window: a press now is late.
            var times = HighlightTimes(HitObject);

            fill.FadeTo(FILL_ALPHA);
            glow.FadeOut();

            using (BeginAbsoluteSequence(times.glowStart))
                glow.FadeTo(GLOW_PEAK, times.due - times.glowStart, Easing.In);

            using (BeginAbsoluteSequence(times.due))
                glow.FadeOut(times.greatEnd - times.due, Easing.Out);

            using (BeginAbsoluteSequence(times.greatEnd))
                fill.FadeTo(LATE_ALPHA, times.okEnd - times.greatEnd);
        }

        /// <summary>
        /// When the square starts to brighten, when it is brightest (the note is due), when the glow is gone (the Great
        /// window ends) and when the square has faded (the Ok window ends).
        /// </summary>
        public static (double glowStart, double due, double greatEnd, double okEnd) HighlightTimes(KeyboardHitObject note)
        {
            double due = note.StartTime;
            double great = note.HitWindows.WindowFor(HitResult.Great);
            double ok = note.HitWindows.WindowFor(HitResult.Ok);

            return (due - Math.Min(GLOW_LEAD_IN, note.AppearOffset), due, due + great, due + ok);
        }

        public bool OnPressed(KeyBindingPressEvent<KeyboardAction> e)
        {
            if (e.Action != HitObject.Key || Judged)
                return false;

            // Far too early for this note: the press may have been meant for a note on a key next to this one.
            if (HitObject.HitWindows.ResultFor(TimeOffset) == HitResult.Miss && playfield.HitNeighbourOf(e.Action))
                return true;

            // Both keys went down together: the note's own one counts. Checked by time, not by whether the slip is judged
            // yet, so a replay gives the same result at any frame rate.
            if (slip != null && Time.Current - slip.Value.Time <= SAME_PRESS)
                slip = null;

            return UpdateResult(true);
        }

        /// <summary>
        /// Keys pressed at most this far apart, in ms, are one press by a finger that landed on both. It is also how long
        /// a slip waits for the note's own key before it is judged.
        /// </summary>
        public const double SAME_PRESS = 30;

        /// <summary>The press on a neighbouring key that hit this note, or null.</summary>
        private (KeyboardAction Key, double Time, HitResult Result)? slip;

        /// <summary>Whether a neighbouring key hit this note and a press on its own key now would only correct that.</summary>
        public bool IsCorrectedBy(KeyboardAction pressed)
            => slip != null && Judged && pressed == HitObject.Key && TimeOffset <= HitObject.HitWindows.WindowFor(HitResult.Meh);

        /// <summary>Whether this note was hit with its own key so recently that a key next to it now belongs to the same press.</summary>
        public bool WasJustHit => IsHit && slip == null && Time.Current - Result.TimeAbsolute <= SAME_PRESS;

        protected override JudgementResult CreateResult(Judgement judgement) => new KeyboardJudgementResult(HitObject, judgement);

        /// <summary>How late it is for this note, in ms (negative: early).</summary>
        public double TimeOffset => Time.Current - HitObject.StartTime;

        /// <summary>
        /// What pressing a key next to this note's key gives right now: one step less than the key itself. None when that is
        /// not a hit; the note then stays, so it can still be hit with its own key.
        /// </summary>
        public HitResult NeighbourResult
        {
            get
            {
                // Like UpdateResult: nothing is judged while rewinding.
                if (Judged || slip != null || Time.Elapsed < 0)
                    return HitResult.None;

                switch (HitObject.HitWindows.ResultFor(TimeOffset))
                {
                    case HitResult.Great:
                        return HitResult.Ok;

                    case HitResult.Ok:
                        return HitResult.Meh;

                    default:
                        return HitResult.None;
                }
            }
        }

        public void HitByNeighbour(KeyboardAction pressed) => slip = (pressed, Time.Current, NeighbourResult);

        public void OnReleased(KeyBindingReleaseEvent<KeyboardAction> e)
        {
        }

        protected override void CheckForResult(bool userTriggered, double timeOffset)
        {
            // Rewound to before the slip.
            if (slip != null && Time.Current < slip.Value.Time)
                slip = null;

            if (slip != null)
            {
                if (Time.Current - slip.Value.Time > SAME_PRESS)
                {
                    ((KeyboardJudgementResult)Result).SlipOffset = slip.Value.Time - HitObject.StartTime;
                    ApplyResult(slip.Value.Result);
                }

                return;
            }

            ((KeyboardJudgementResult)Result).SlipOffset = null;

            if (!userTriggered)
            {
                if (!HitObject.HitWindows.CanBeHit(timeOffset))
                    ApplyMinResult();

                return;
            }

            var result = HitObject.HitWindows.ResultFor(timeOffset);

            if (result == HitResult.None)
                return;

            ApplyResult(result);
        }

        protected override void UpdateHitStateTransforms(ArmedState state)
        {
            base.UpdateHitStateTransforms(state);

            switch (state)
            {
                case ArmedState.Hit:
                    this.ScaleTo(1.25f, 250, Easing.OutQuint);

                    // Hit from the key next to it: the square slips towards that key, which shows why it was not a Great.
                    if (slip != null)
                    {
                        var towards = playfield.Layout[slip.Value.Key].Centre - playfield.Layout[HitObject.Key].Centre;
                        this.MoveToOffset(towards * KeyboardPlayfield.KEY_SIZE * 0.4f, 250, Easing.OutQuint);
                    }

                    this.FadeOut(250, Easing.OutQuint).Expire();
                    break;

                case ArmedState.Miss:
                    // A missed note keeps its own colour: turning red said nothing on a red note, and on any other
                    // colour it looked like a new red note for a moment. It shrinks away instead (a hit note grows),
                    // and the miss itself is shown by the judgement under the letter.
                    glow.FadeOut(100);
                    this.ScaleTo(0.8f, 400, Easing.OutQuint);
                    this.FadeOut(400, Easing.InQuint).Expire();
                    break;
            }
        }
    }
}
