using System;

namespace SimOverlay.Core
{
    /// <summary>
    /// Applies standard WS_EX_TOPMOST style via SetWindowPos.
    /// Does not attempt exclusive topmost over secure desktops or elevated windows.
    /// </summary>
    public static class WindowZOrder
    {
        public static bool SetAlwaysOnTop(IntPtr hwnd, bool enabled)
        {
            if (hwnd == IntPtr.Zero || !NativeMethods.IsWindow(hwnd))
            {
                return false;
            }

            var insertAfter = enabled ? NativeMethods.HwndTopMost : NativeMethods.HwndNoTopMost;
            return NativeMethods.SetWindowPos(
                hwnd,
                insertAfter,
                0,
                0,
                0,
                0,
                NativeMethods.SwpNoMove | NativeMethods.SwpNoSize | NativeMethods.SwpNoActivate);
        }

        public static bool MoveResize(IntPtr hwnd, ScreenRect bounds, bool activate = false)
        {
            if (hwnd == IntPtr.Zero || !NativeMethods.IsWindow(hwnd))
            {
                return false;
            }

            uint flags = NativeMethods.SwpShowWindow | NativeMethods.SwpFrameChanged;
            if (!activate)
            {
                flags |= NativeMethods.SwpNoActivate;
            }

            return NativeMethods.SetWindowPos(
                hwnd,
                IntPtr.Zero,
                bounds.X,
                bounds.Y,
                bounds.Width,
                bounds.Height,
                flags);
        }
    }
}
