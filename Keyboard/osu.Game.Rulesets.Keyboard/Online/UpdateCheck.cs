// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using osu.Framework.Development;
using osu.Framework.IO.Network;
using osu.Framework.Logging;
using osu.Framework.Platform;
using osu.Game.Overlays;
using osu.Game.Overlays.Notifications;
using osu.Game.Rulesets.Keyboard.Localisation;
using osu.Game.Updater;

namespace osu.Game.Rulesets.Keyboard.Online
{
    /// <summary>Asks GitHub once per run of osu! whether a newer keybosu! is out, and if so says so in a notification.</summary>
    public static class UpdateCheck
    {
        public const string RELEASES_URL = KeyboardRuleset.PROJECT_URL + "/releases";

        private const string latest_release_url = "https://api.github.com/repos/egehankara/keybosu/releases/latest";

        private static bool started;

        public static void Start(INotificationOverlay? notifications, GameHost host)
        {
            // Tests show the icon too, and must not go online.
            if (started || DebugUtils.IsNUnitRunning)
                return;

            started = true;

            Task.Run(async () =>
            {
                try
                {
                    using var request = new Request();
                    await request.PerformAsync().ConfigureAwait(false);

                    var latest = Read(request.GetResponseString());

                    if (latest == null || !IsNewer(latest.Value.Tag, KeyboardRuleset.VERSION))
                        return;

                    string url = latest.Value.Url;
                    notifications?.Post(new SimpleNotification
                    {
                        Text = KeyboardStrings.NewVersion(latest.Value.Tag.TrimStart('v')),
                        Activated = () =>
                        {
                            ExternalOpener.OpenUrl(host, url);
                            return true;
                        },
                    });
                }
                catch (Exception e)
                {
                    Logger.Log($"keybosu could not check for a new version: {e.Message}");
                }
            });
        }

        /// <summary>
        /// The tag and page of a release, from GitHub's answer; null if it has no tag. A page that is not keybosu!'s own on
        /// GitHub is replaced by the releases page.
        /// </summary>
        public static (string Tag, string Url)? Read(string? json)
        {
            var release = string.IsNullOrEmpty(json) ? null : JsonConvert.DeserializeObject<GitHubRelease>(json);

            if (string.IsNullOrEmpty(release?.TagName))
                return null;

            string? url = release.HtmlUrl;
            return (release.TagName, url != null && url.StartsWith(KeyboardRuleset.PROJECT_URL + "/", StringComparison.Ordinal) ? url : RELEASES_URL);
        }

        /// <summary>Whether a tag such as "v1.3.0" is a higher version than "1.2.0". Anything that is not three numbers is not.</summary>
        public static bool IsNewer(string tag, string installed)
        {
            var latest = parse(tag);
            var current = parse(installed);
            return latest != null && current != null && latest > current;
        }

        private static Version? parse(string version)
        {
            string[] parts = version.TrimStart('v').Split('.');

            if (parts.Length != 3 || !int.TryParse(parts[0], out int major) || !int.TryParse(parts[1], out int minor) || !int.TryParse(parts[2], out int patch)
                || major < 0 || minor < 0 || patch < 0)
                return null;

            return new Version(major, minor, patch);
        }

        private class Request : WebRequest
        {
            public Request()
                : base(latest_release_url)
            {
                Timeout = 5000;
                AllowRetryOnTimeout = false;
            }

            // GitHub's API turns away requests without one.
            protected override string UserAgent => "keybosu";
        }
    }
}
