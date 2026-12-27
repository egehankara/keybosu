// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Text;
using osu.Framework.Logging;
using osu.Framework.Platform;

namespace osu.Game.Rulesets.Keyboard.Online
{
    /// <summary>
    /// Opens a web page in front of osu!.
    /// <para>
    /// osu!framework opens it with xdg-open on Linux, which on Wayland gives the browser no activation token, so
    /// desktops such as GNOME leave it behind osu!. SDL (which runs osu!'s window) can ask Wayland for a token and pass it
    /// on, so on Linux this goes through SDL, on osu!'s window thread as SDL needs. Elsewhere, or if that fails, it falls
    /// back to osu!framework's own way.
    /// </para>
    /// </summary>
    public static class ExternalOpener
    {
        public static void OpenUrl(GameHost host, string url)
        {
            if (!OperatingSystem.IsLinux())
            {
                host.OpenUrlExternally(url);
                return;
            }

            openWithSdl(host, url, () => host.OpenUrlExternally(url));
        }

        private static void openWithSdl(GameHost host, string uri, Action fallback)
        {
            if (host.InputThread == null)
            {
                fallback();
                return;
            }

            host.InputThread.Scheduler.Add(() =>
            {
                bool opened;

                try
                {
                    opened = openUrl(uri);
                }
                catch (Exception e)
                {
                    Logger.Error(e, $"keybosu could not open {uri} through SDL");
                    opened = false;
                }

                if (!opened)
                    fallback();
            });
        }

        private static unsafe bool openUrl(string uri)
        {
            byte[] utf8 = Encoding.UTF8.GetBytes(uri + "\0");

            fixed (byte* pointer = utf8)
                return SDL.SDL3.SDL_OpenURL(pointer);
        }
    }
}
