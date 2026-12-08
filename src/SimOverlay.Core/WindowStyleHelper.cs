using System;

namespace SimOverlay.Core
{
    /// <summary>
    /// Opacity and click-through helpers using layered / transparent extended styles.
    /// Safe to call repeatedly when toggling modes.
    /// </summary>
    public static class WindowStyleHelper
    {
        public static bool SetClickThrough(IntPtr hwnd, bool enabled)
        {
            if (hwnd == IntPtr.Zero || !NativeMethods.IsWindow(hwnd))
            {
                return false;
            }

            var exStyle = NativeMethods.GetWindowLongPtr(hwnd, NativeMethods.GwlExStyle).ToInt64();
            if (enabled)
            {
                exStyle |= NativeMethods.WsExLayered | NativeMethods.WsExTransparent;
            }
            else
            {
                exStyle &= ~NativeMethods.WsExTransparent;
            }

            NativeMethods.SetWindowLongPtr(hwnd, NativeMethods.GwlExStyle, new IntPtr(exStyle));
            NativeMethods.SetWindowPos(
                hwnd,
                IntPtr.Zero,
                0,
                0,
                0,
                0,
                NativeMethods.SwpNoMove | NativeMethods.SwpNoSize | NativeMethods.SwpNoZOrder |
                NativeMethods.SwpNoActivate | NativeMethods.SwpFrameChanged);
            return true;
        }

        public static bool SetOpacity(IntPtr hwnd, int opacityPercent)
        {
            if (hwnd == IntPtr.Zero || !NativeMethods.IsWindow(hwnd))
            {
                return false;
            }

            opacityPercent = ClampOpacity(opacityPercent);
            var exStyle = NativeMethods.GetWindowLongPtr(hwnd, NativeMethods.GwlExStyle).ToInt64();
            exStyle |= NativeMethods.WsExLayered;
            NativeMethods.SetWindowLongPtr(hwnd, NativeMethods.GwlExStyle, new IntPtr(exStyle));

            var alpha = (byte)Math.Round(opacityPercent * 255.0 / 100.0);
            return NativeMethods.SetLayeredWindowAttributes(hwnd, 0, alpha, NativeMethods.LwaAlpha);
        }

        public static int ClampOpacity(int opacityPercent)
        {
            if (opacityPercent < 20) return 20;
            if (opacityPercent > 100) return 100;
            return opacityPercent;
        }

        public static bool IsClickThrough(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero || !NativeMethods.IsWindow(hwnd))
            {
                return false;
            }

            var exStyle = NativeMethods.GetWindowLongPtr(hwnd, NativeMethods.GwlExStyle).ToInt64();
            return (exStyle & NativeMethods.WsExTransparent) == NativeMethods.WsExTransparent;
        }
    }
}
