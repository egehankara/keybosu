// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Runtime.InteropServices;

namespace osu.Game.Rulesets.Keyboard.Online
{
    /// <summary>Links to the project's GitHub issues, with the issue forms in .github/ISSUE_TEMPLATE.</summary>
    public static class Feedback
    {
        public const string BUG_TEMPLATE = "bug_report.yml";

        public const string FEEDBACK_TEMPLATE = "feedback.yml";

        /// <summary>
        /// A new issue from one of the forms, its "environment" field filled in with what a bug report needs
        /// (GitHub fills a form's fields by their ids).
        /// </summary>
        public static string NewIssueUrl(string template, string? osuVersion, KeyboardLayoutType layout)
        {
            string environment = $"keybosu!: {KeyboardRuleset.VERSION}\n"
                                 + $"osu!: {osuVersion ?? "?"}\n"
                                 + $"OS: {RuntimeInformation.OSDescription}\n"
                                 + $"Keyboard layout: {layout}";

            return $"{KeyboardRuleset.PROJECT_URL}/issues/new?template={template}&environment={Uri.EscapeDataString(environment)}";
        }
    }
}
