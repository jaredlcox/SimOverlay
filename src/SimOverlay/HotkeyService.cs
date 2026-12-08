using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SimOverlay.Core;

namespace SimOverlay
{
    internal enum OverlayHotkey
    {
        ToggleVisible = 1,
        ToggleClickThrough = 2,
        ToggleBorderless = 3,
        OpacityUp = 4,
        OpacityDown = 5
    }

    /// <summary>
    /// Registers per-user global hotkeys (no admin). Conflicts are reported; never throws on register failure.
    /// </summary>
    internal sealed class HotkeyService : IDisposable
    {
        private readonly IntPtr _hwnd;
        private readonly Dictionary<int, OverlayHotkey> _registered = new Dictionary<int, OverlayHotkey>();
        private bool _disposed;

        public HotkeyService(IntPtr hwnd)
        {
            _hwnd = hwnd;
        }

        public event EventHandler<OverlayHotkey> HotkeyPressed;

        public IList<string> RegisterDefaults()
        {
            UnregisterAll();
            var failures = new List<string>();

            TryRegister(OverlayHotkey.ToggleVisible, NativeMethods.ModControl | NativeMethods.ModShift, (uint)Keys.O, "Ctrl+Shift+O", failures);
            TryRegister(OverlayHotkey.ToggleClickThrough, NativeMethods.ModControl | NativeMethods.ModShift, (uint)Keys.C, "Ctrl+Shift+C", failures);
            TryRegister(OverlayHotkey.ToggleBorderless, NativeMethods.ModControl | NativeMethods.ModShift, (uint)Keys.B, "Ctrl+Shift+B", failures);
            TryRegister(OverlayHotkey.OpacityUp, NativeMethods.ModControl | NativeMethods.ModShift, (uint)Keys.Up, "Ctrl+Shift+Up", failures);
            TryRegister(OverlayHotkey.OpacityDown, NativeMethods.ModControl | NativeMethods.ModShift, (uint)Keys.Down, "Ctrl+Shift+Down", failures);

            return failures;
        }

        public void UnregisterAll()
        {
            foreach (var id in new List<int>(_registered.Keys))
            {
                NativeMethods.UnregisterHotKey(_hwnd, id);
            }

            _registered.Clear();
        }

        public bool ProcessMessage(ref Message m)
        {
            if (m.Msg != NativeMethods.WmHotkey)
            {
                return false;
            }

            var id = m.WParam.ToInt32();
            OverlayHotkey hotkey;
            if (_registered.TryGetValue(id, out hotkey))
            {
                HotkeyPressed?.Invoke(this, hotkey);
                return true;
            }

            return false;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            UnregisterAll();
        }

        private void TryRegister(OverlayHotkey hotkey, uint modifiers, uint key, string label, IList<string> failures)
        {
            var id = (int)hotkey;
            if (NativeMethods.RegisterHotKey(_hwnd, id, modifiers | NativeMethods.ModNoRepeat, key))
            {
                _registered[id] = hotkey;
            }
            else
            {
                failures.Add(label);
            }
        }
    }
}
