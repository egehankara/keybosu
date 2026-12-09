// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using osu.Framework.Graphics.Containers;

namespace osu.Game.Rulesets.Keyboard.UI
{
    /// <summary>
    /// A masked, rounded key shape whose corners never get rounder than a pill.
    /// The framework draws broken shapes when the corner radius is more than half the shorter side,
    /// which happens with a big gap (smaller keys) and a big corner setting together.
    /// </summary>
    public partial class KeyFace : Container
    {
        /// <summary>The corner radius asked for; the one drawn is at most half the shorter side.</summary>
        public float WantedCornerRadius { get; set; }

        public KeyFace()
        {
            Masking = true;
        }

        protected override void Update()
        {
            base.Update();
            CornerRadius = Math.Max(0, Math.Min(WantedCornerRadius, Math.Min(DrawWidth, DrawHeight) / 2));
        }
    }
}
