using System;
using System.Collections.Generic;
using System.Text;

namespace SimOverlay.Core
{
    /// <summary>
    /// Locates the main Chromium app window for a process id.
    /// </summary>
    public static class BrowserWindowLocator
    {
        private static readonly string[] PreferredClasses =
        {
            "Chrome_WidgetWin_1",
            "Chrome_WidgetWin_0"
        };

        public static IntPtr FindMainWindow(int processId, int minimumWidth = 200, int minimumHeight = 150)
        {
            if (processId <= 0)
            {
                return IntPtr.Zero;
            }

            var matches = new List<WindowCandidate>();
            NativeMethods.EnumWindows((hWnd, lParam) =>
            {
                uint windowPid;
                NativeMethods.GetWindowThreadProcessId(hWnd, out windowPid);
                if ((int)windowPid != processId)
                {
                    return true;
                }

                if (!NativeMethods.IsWindowVisible(hWnd))
                {
                    return true;
                }

                // Prefer top-level roots.
                var root = NativeMethods.GetAncestor(hWnd, NativeMethods.GaRoot);
                if (root != IntPtr.Zero && root != hWnd)
                {
                    return true;
                }

                NativeMethods.Rect rect;
                if (!NativeMethods.GetWindowRect(hWnd, out rect))
                {
                    return true;
                }

                var width = rect.Right - rect.Left;
                var height = rect.Bottom - rect.Top;
                if (width < minimumWidth || height < minimumHeight)
                {
                    return true;
                }

                var className = GetClassName(hWnd);
                var title = GetWindowText(hWnd);
                var score = 0;
                for (var i = 0; i < PreferredClasses.Length; i++)
                {
                    if (string.Equals(className, PreferredClasses[i], StringComparison.Ordinal))
                    {
                        score += 100 - i;
                        break;
                    }
                }

                if (!string.IsNullOrWhiteSpace(title))
                {
                    score += 10;
                }

                score += Math.Min(width * height / 10000, 50);
                matches.Add(new WindowCandidate(hWnd, score, width * height));
                return true;
            }, IntPtr.Zero);

            if (matches.Count == 0)
            {
                return IntPtr.Zero;
            }

            matches.Sort((a, b) =>
            {
                var scoreCmp = b.Score.CompareTo(a.Score);
                return scoreCmp != 0 ? scoreCmp : b.Area.CompareTo(a.Area);
            });

            return matches[0].Handle;
        }

        private static string GetClassName(IntPtr hWnd)
        {
            var sb = new StringBuilder(256);
            NativeMethods.GetClassName(hWnd, sb, sb.Capacity);
            return sb.ToString();
        }

        private static string GetWindowText(IntPtr hWnd)
        {
            var sb = new StringBuilder(512);
            NativeMethods.GetWindowText(hWnd, sb, sb.Capacity);
            return sb.ToString();
        }

        private sealed class WindowCandidate
        {
            public WindowCandidate(IntPtr handle, int score, int area)
            {
                Handle = handle;
                Score = score;
                Area = area;
            }

            public IntPtr Handle { get; }
            public int Score { get; }
            public int Area { get; }
        }
    }
}
