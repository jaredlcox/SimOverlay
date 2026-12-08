using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SimOverlay
{
    /// <summary>
    /// Owns the NotifyIcon and tray context menu for show/hide/exit and preference toggles.
    /// </summary>
    internal sealed class TrayIconController : IDisposable
    {
        private readonly NotifyIcon _notifyIcon;
        private readonly ContextMenuStrip _menu;
        private readonly ToolStripMenuItem _showItem;
        private readonly ToolStripMenuItem _hideItem;
        private readonly ToolStripMenuItem _alwaysOnTopItem;
        private readonly ToolStripMenuItem _clickThroughItem;
        private readonly ToolStripMenuItem _borderlessItem;
        private readonly ToolStripMenuItem _minimizeToTrayItem;
        private readonly ToolStripMenuItem _closeToTrayItem;
        private readonly ToolStripMenuItem _startWithWindowsItem;
        private readonly ToolStripMenuItem _hotkeysItem;
        private readonly ToolStripMenuItem _exitItem;
        private readonly Icon _ownedIcon;
        private bool _disposed;

        public TrayIconController()
        {
            _ownedIcon = CreateAppIcon();
            _menu = new ContextMenuStrip();

            _showItem = new ToolStripMenuItem("Show SimOverlay");
            _hideItem = new ToolStripMenuItem("Hide");
            _alwaysOnTopItem = new ToolStripMenuItem("Always on top") { CheckOnClick = true };
            _clickThroughItem = new ToolStripMenuItem("Click-through") { CheckOnClick = true };
            _borderlessItem = new ToolStripMenuItem("Borderless") { CheckOnClick = true };
            _minimizeToTrayItem = new ToolStripMenuItem("Minimize to tray") { CheckOnClick = true };
            _closeToTrayItem = new ToolStripMenuItem("Close to tray") { CheckOnClick = true };
            _startWithWindowsItem = new ToolStripMenuItem("Start with Windows") { CheckOnClick = true };
            _hotkeysItem = new ToolStripMenuItem("Global hotkeys") { CheckOnClick = true };
            _exitItem = new ToolStripMenuItem("Exit");

            _showItem.Click += (s, e) => ShowRequested?.Invoke(this, EventArgs.Empty);
            _hideItem.Click += (s, e) => HideRequested?.Invoke(this, EventArgs.Empty);
            _alwaysOnTopItem.CheckedChanged += (s, e) => AlwaysOnTopChanged?.Invoke(this, _alwaysOnTopItem.Checked);
            _clickThroughItem.CheckedChanged += (s, e) => ClickThroughChanged?.Invoke(this, _clickThroughItem.Checked);
            _borderlessItem.CheckedChanged += (s, e) => BorderlessChanged?.Invoke(this, _borderlessItem.Checked);
            _minimizeToTrayItem.CheckedChanged += (s, e) => MinimizeToTrayChanged?.Invoke(this, _minimizeToTrayItem.Checked);
            _closeToTrayItem.CheckedChanged += (s, e) => CloseToTrayChanged?.Invoke(this, _closeToTrayItem.Checked);
            _startWithWindowsItem.CheckedChanged += (s, e) => StartWithWindowsChanged?.Invoke(this, _startWithWindowsItem.Checked);
            _hotkeysItem.CheckedChanged += (s, e) => HotkeysChanged?.Invoke(this, _hotkeysItem.Checked);
            _exitItem.Click += (s, e) => ExitRequested?.Invoke(this, EventArgs.Empty);

            _menu.Items.Add(_showItem);
            _menu.Items.Add(_hideItem);
            _menu.Items.Add(new ToolStripSeparator());
            _menu.Items.Add(_alwaysOnTopItem);
            _menu.Items.Add(_clickThroughItem);
            _menu.Items.Add(_borderlessItem);
            _menu.Items.Add(_minimizeToTrayItem);
            _menu.Items.Add(_closeToTrayItem);
            _menu.Items.Add(_startWithWindowsItem);
            _menu.Items.Add(_hotkeysItem);
            _menu.Items.Add(new ToolStripSeparator());
            _menu.Items.Add(_exitItem);

            _notifyIcon = new NotifyIcon
            {
                Text = "SimOverlay",
                Icon = _ownedIcon,
                Visible = true,
                ContextMenuStrip = _menu
            };
            _notifyIcon.DoubleClick += (s, e) => ShowRequested?.Invoke(this, EventArgs.Empty);
        }

        public event EventHandler ShowRequested;
        public event EventHandler HideRequested;
        public event EventHandler ExitRequested;
        public event EventHandler<bool> AlwaysOnTopChanged;
        public event EventHandler<bool> ClickThroughChanged;
        public event EventHandler<bool> BorderlessChanged;
        public event EventHandler<bool> MinimizeToTrayChanged;
        public event EventHandler<bool> CloseToTrayChanged;
        public event EventHandler<bool> StartWithWindowsChanged;
        public event EventHandler<bool> HotkeysChanged;

        public void SyncMenuState(
            bool alwaysOnTop,
            bool clickThrough,
            bool borderless,
            bool minimizeToTray,
            bool closeToTray,
            bool startWithWindows,
            bool hotkeysEnabled,
            bool windowVisible)
        {
            _alwaysOnTopItem.Checked = alwaysOnTop;
            _clickThroughItem.Checked = clickThrough;
            _borderlessItem.Checked = borderless;
            _minimizeToTrayItem.Checked = minimizeToTray;
            _closeToTrayItem.Checked = closeToTray;
            _startWithWindowsItem.Checked = startWithWindows;
            _hotkeysItem.Checked = hotkeysEnabled;
            _showItem.Enabled = !windowVisible;
            _hideItem.Enabled = windowVisible;
        }

        public void ShowBalloon(string title, string text)
        {
            try
            {
                _notifyIcon.BalloonTipTitle = title ?? "SimOverlay";
                _notifyIcon.BalloonTipText = text ?? string.Empty;
                _notifyIcon.ShowBalloonTip(2500);
            }
            catch
            {
                // Balloon tips can fail under restricted shells; ignore.
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _notifyIcon.Visible = false;
            _notifyIcon.Dispose();
            _menu.Dispose();
            _ownedIcon.Dispose();
        }

        private static Icon CreateAppIcon()
        {
            using (var bitmap = new Bitmap(16, 16))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.FromArgb(20, 90, 55));
                using (var brush = new SolidBrush(Color.White))
                {
                    graphics.FillEllipse(brush, 3, 3, 10, 10);
                }

                using (var brush = new SolidBrush(Color.FromArgb(20, 90, 55)))
                {
                    graphics.FillEllipse(brush, 6, 6, 4, 4);
                }

                var handle = bitmap.GetHicon();
                try
                {
                    using (var temp = Icon.FromHandle(handle))
                    {
                        return (Icon)temp.Clone();
                    }
                }
                finally
                {
                    DestroyIcon(handle);
                }
            }
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool DestroyIcon(IntPtr handle);
    }
}
