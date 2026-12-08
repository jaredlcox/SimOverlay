using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SimOverlay.Core;

namespace SimOverlay
{
    public sealed class MainForm : Form
    {
        private readonly AppPaths _paths;
        private readonly AppSettings _settings;
        private readonly BrowserLauncher _launcher;
        private readonly BrowserSession _session;
        private readonly StartupRegistration _startup;
        private readonly TrayIconController _tray;
        private readonly Timer _persistTimer;
        private readonly Timer _syncTimer;

        private readonly Panel _toolbar;
        private readonly TextBox _urlBox;
        private readonly Button _launchButton;
        private readonly Button _stopButton;
        private readonly CheckBox _topMostCheck;
        private readonly CheckBox _startWithWindowsCheck;
        private readonly Label _statusLabel;
        private readonly Panel _contentPanel;
        private readonly Label _contentHint;

        private bool _suspendPersist;
        private bool _isClosing;
        private bool _exitRequested;
        private bool _syncingUi;

        public MainForm()
        {
            _paths = new AppPaths();
            _paths.EnsureUserDirectories();
            _settings = AppSettings.Load(_paths.SettingsPath);
            _launcher = new BrowserLauncher(_paths);
            _session = new BrowserSession(_launcher);
            _startup = new StartupRegistration();

            // Keep settings and registry in sync on launch (registry is source of truth for enabled state).
            _settings.StartWithWindows = _startup.IsEnabled();

            Text = "SimOverlay";
            Name = "SimOverlayMain";
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimumSize = new Size(520, 360);
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = true;
            KeyPreview = true;

            _toolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 96,
                Padding = new Padding(8),
                BackColor = Color.FromArgb(32, 36, 40)
            };

            var title = new Label
            {
                AutoSize = true,
                Text = "SimOverlay  v" + AppVersion.FromExecutingAssembly(),
                ForeColor = Color.White,
                Location = new Point(12, 10),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point)
            };

            _urlBox = new TextBox
            {
                Location = new Point(12, 36),
                Width = 360,
                Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right,
                Text = _settings.LastUrl
            };

            _launchButton = new Button
            {
                Text = "Open",
                Location = new Point(380, 34),
                Size = new Size(64, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            _launchButton.Click += (s, e) => LaunchOrSyncBrowser();

            _stopButton = new Button
            {
                Text = "Stop",
                Location = new Point(450, 34),
                Size = new Size(64, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            _stopButton.Click += (s, e) => StopBrowser();

            _topMostCheck = new CheckBox
            {
                Text = "Always on top",
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(12, 68),
                Checked = _settings.AlwaysOnTop
            };
            _topMostCheck.CheckedChanged += OnTopMostChanged;

            _startWithWindowsCheck = new CheckBox
            {
                Text = "Start with Windows",
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(140, 68),
                Checked = _settings.StartWithWindows
            };
            _startWithWindowsCheck.CheckedChanged += OnStartWithWindowsChanged;

            _toolbar.Controls.Add(title);
            _toolbar.Controls.Add(_urlBox);
            _toolbar.Controls.Add(_launchButton);
            _toolbar.Controls.Add(_stopButton);
            _toolbar.Controls.Add(_topMostCheck);
            _toolbar.Controls.Add(_startWithWindowsCheck);
            _toolbar.Resize += (s, e) => LayoutToolbar();

            _contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(24, 26, 28)
            };

            _contentHint = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(180, 180, 180),
                Text = "Browser content aligns to this area." + Environment.NewLine +
                       "Enter a URL and click Open." + Environment.NewLine + Environment.NewLine +
                       "Minimize or close can send SimOverlay to the tray."
            };
            _contentPanel.Controls.Add(_contentHint);

            _statusLabel = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 24,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 8, 0),
                BackColor = Color.FromArgb(40, 44, 48),
                ForeColor = Color.Gainsboro,
                Text = "Ready"
            };

            Controls.Add(_contentPanel);
            Controls.Add(_statusLabel);
            Controls.Add(_toolbar);

            _persistTimer = new Timer { Interval = 400 };
            _persistTimer.Tick += (s, e) =>
            {
                _persistTimer.Stop();
                PersistSettings();
            };

            _syncTimer = new Timer { Interval = 250 };
            _syncTimer.Tick += (s, e) => SyncBrowserWindow();

            _tray = new TrayIconController();
            _tray.ShowRequested += (s, e) => ShowFromTray();
            _tray.HideRequested += (s, e) => HideToTray(showBalloon: false);
            _tray.ExitRequested += (s, e) => ExitApplication();
            _tray.AlwaysOnTopChanged += (s, enabled) =>
            {
                if (_syncingUi) return;
                _topMostCheck.Checked = enabled;
            };
            _tray.MinimizeToTrayChanged += (s, enabled) =>
            {
                if (_syncingUi) return;
                _settings.MinimizeToTray = enabled;
                PersistSettings();
                SyncTrayMenu();
            };
            _tray.CloseToTrayChanged += (s, enabled) =>
            {
                if (_syncingUi) return;
                _settings.CloseToTray = enabled;
                PersistSettings();
                SyncTrayMenu();
            };
            _tray.StartWithWindowsChanged += (s, enabled) =>
            {
                if (_syncingUi) return;
                _startWithWindowsCheck.Checked = enabled;
            };

            Load += OnFormLoad;
            LocationChanged += (s, e) => SchedulePersist();
            SizeChanged += (s, e) =>
            {
                SchedulePersist();
                SyncBrowserWindow();
            };
            Resize += OnResize;
            FormClosing += OnFormClosing;
            KeyDown += OnKeyDown;
            VisibleChanged += (s, e) => SyncTrayMenu();

            LayoutToolbar();
            RefreshBrowserAvailability();
            SyncTrayMenu();
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            ApplyRestoredBounds();
            TopMost = _settings.AlwaysOnTop;
            WindowZOrder.SetAlwaysOnTop(Handle, _settings.AlwaysOnTop);
            SetStatus("Overlay ready. Use the tray icon to show, hide, or exit.");
            SyncTrayMenu();
        }

        private void ApplyRestoredBounds()
        {
            _suspendPersist = true;
            try
            {
                var workingAreas = Screen.AllScreens
                    .Select(s => new ScreenRect(s.WorkingArea.X, s.WorkingArea.Y, s.WorkingArea.Width, s.WorkingArea.Height))
                    .ToList();

                var desired = new ScreenRect(
                    _settings.WindowX,
                    _settings.WindowY,
                    _settings.WindowWidth,
                    _settings.WindowHeight);

                var clamped = WindowBoundsHelper.ClampToWorkingAreas(desired, workingAreas);
                Bounds = new Rectangle(clamped.X, clamped.Y, clamped.Width, clamped.Height);
            }
            finally
            {
                _suspendPersist = false;
            }
        }

        private void LayoutToolbar()
        {
            var right = _toolbar.ClientSize.Width - 12;
            _stopButton.Left = right - _stopButton.Width;
            _launchButton.Left = _stopButton.Left - 8 - _launchButton.Width;
            _urlBox.Width = Math.Max(120, _launchButton.Left - 20 - _urlBox.Left);
        }

        private void RefreshBrowserAvailability()
        {
            var browser = _launcher.FindPreferredBrowser();
            if (browser == null)
            {
                _launchButton.Enabled = false;
                SetStatus("No Edge/Chrome found. Install a Chromium browser to open content.", error: true);
            }
            else
            {
                _launchButton.Enabled = true;
                SetStatus("Browser: " + browser.Name);
            }
        }

        private void LaunchOrSyncBrowser()
        {
            try
            {
                var url = (_urlBox.Text ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(url))
                {
                    SetStatus("Enter a URL first.", error: true);
                    return;
                }

                if (!url.Contains("://"))
                {
                    url = "https://" + url;
                    _urlBox.Text = url;
                }

                _settings.LastUrl = url;
                var bounds = GetContentScreenBounds();
                if (_session.IsRunning)
                {
                    if (!_session.SyncBounds(bounds, _topMostCheck.Checked))
                    {
                        _session.TryAttachWindow(TimeSpan.FromSeconds(2));
                        _session.SyncBounds(bounds, _topMostCheck.Checked);
                    }
                    SetStatus("Repositioned browser window.");
                }
                else
                {
                    SetStatus("Launching browser...");
                    _session.Start(url, bounds, _topMostCheck.Checked);
                    if (_session.WindowHandle == IntPtr.Zero)
                    {
                        _session.TryAttachWindow(TimeSpan.FromSeconds(5));
                        _session.SyncBounds(bounds, _topMostCheck.Checked);
                    }

                    _syncTimer.Start();
                    _contentHint.Text = "Browser window is orchestrated to this area." + Environment.NewLine +
                                        "Resize or move SimOverlay to reposition it.";
                    SetStatus(_session.WindowHandle != IntPtr.Zero
                        ? "Browser attached (PID " + _session.ProcessId + ")."
                        : "Browser started; waiting for window handle...");
                }

                PersistSettings();
            }
            catch (Exception ex)
            {
                SetStatus("Launch failed: " + ex.Message, error: true);
                MessageBox.Show(this, ex.Message, "SimOverlay", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StopBrowser()
        {
            _syncTimer.Stop();
            _session.Stop(closeBrowser: true);
            _contentHint.Text = "Browser content aligns to this area." + Environment.NewLine +
                                "Enter a URL and click Open.";
            SetStatus("Browser stopped.");
        }

        private void SyncBrowserWindow()
        {
            if (_isClosing || !_session.IsRunning || !Visible)
            {
                if (!_session.IsRunning)
                {
                    _syncTimer.Stop();
                }

                return;
            }

            _session.SyncBounds(GetContentScreenBounds(), _topMostCheck.Checked);
        }

        private ScreenRect GetContentScreenBounds()
        {
            var screenLocation = _contentPanel.PointToScreen(Point.Empty);
            return new ScreenRect(
                screenLocation.X,
                screenLocation.Y,
                Math.Max(_contentPanel.Width, 200),
                Math.Max(_contentPanel.Height, 150));
        }

        private void OnTopMostChanged(object sender, EventArgs e)
        {
            if (_syncingUi)
            {
                return;
            }

            TopMost = _topMostCheck.Checked;
            WindowZOrder.SetAlwaysOnTop(Handle, _topMostCheck.Checked);
            _settings.AlwaysOnTop = _topMostCheck.Checked;
            SyncBrowserWindow();
            PersistSettings();
            SyncTrayMenu();
        }

        private void OnStartWithWindowsChanged(object sender, EventArgs e)
        {
            if (_syncingUi)
            {
                return;
            }

            try
            {
                _startup.SetEnabled(_startWithWindowsCheck.Checked, Application.ExecutablePath);
                _settings.StartWithWindows = _startWithWindowsCheck.Checked;
                PersistSettings();
                SyncTrayMenu();
                SetStatus(_startWithWindowsCheck.Checked
                    ? "Start with Windows enabled (per-user HKCU Run)."
                    : "Start with Windows disabled.");
            }
            catch (Exception ex)
            {
                _syncingUi = true;
                _startWithWindowsCheck.Checked = _startup.IsEnabled();
                _syncingUi = false;
                SetStatus("Startup registration failed: " + ex.Message, error: true);
                MessageBox.Show(this, ex.Message, "SimOverlay", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnResize(object sender, EventArgs e)
        {
            if (_isClosing || _exitRequested)
            {
                return;
            }

            if (WindowState == FormWindowState.Minimized && _settings.MinimizeToTray)
            {
                HideToTray(showBalloon: true);
            }
        }

        private void HideToTray(bool showBalloon)
        {
            if (!Visible && WindowState == FormWindowState.Minimized)
            {
                // Already hidden path.
            }

            ShowInTaskbar = false;
            Hide();
            WindowState = FormWindowState.Normal;
            SyncTrayMenu();
            if (showBalloon)
            {
                _tray.ShowBalloon("SimOverlay", "Still running in the notification area.");
            }

            SetStatus("Hidden to tray.");
        }

        private void ShowFromTray()
        {
            ShowInTaskbar = true;
            Show();
            if (WindowState == FormWindowState.Minimized)
            {
                WindowState = FormWindowState.Normal;
            }

            Activate();
            TopMost = _settings.AlwaysOnTop;
            WindowZOrder.SetAlwaysOnTop(Handle, _settings.AlwaysOnTop);
            SyncBrowserWindow();
            SyncTrayMenu();
            SetStatus("Restored from tray.");
        }

        private void ExitApplication()
        {
            _exitRequested = true;
            Close();
        }

        private void SyncTrayMenu()
        {
            _syncingUi = true;
            try
            {
                _tray.SyncMenuState(
                    _settings.AlwaysOnTop,
                    _settings.MinimizeToTray,
                    _settings.CloseToTray,
                    _settings.StartWithWindows,
                    Visible && WindowState != FormWindowState.Minimized);
            }
            finally
            {
                _syncingUi = false;
            }
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && _urlBox.Focused)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                LaunchOrSyncBrowser();
            }
            else if (e.Control && e.KeyCode == Keys.L)
            {
                _urlBox.Focus();
                _urlBox.SelectAll();
                e.Handled = true;
            }
        }

        private void SchedulePersist()
        {
            if (_suspendPersist || _isClosing || !IsHandleCreated)
            {
                return;
            }

            _persistTimer.Stop();
            _persistTimer.Start();
        }

        private void PersistSettings()
        {
            if (_suspendPersist || !IsHandleCreated)
            {
                return;
            }

            if (Visible && WindowState == FormWindowState.Normal)
            {
                _settings.WindowX = Left;
                _settings.WindowY = Top;
                _settings.WindowWidth = Width;
                _settings.WindowHeight = Height;

                var screen = Screen.FromControl(this);
                _settings.MonitorDeviceName = screen != null ? screen.DeviceName : null;
            }

            _settings.AlwaysOnTop = _topMostCheck.Checked;
            _settings.LastUrl = (_urlBox.Text ?? string.Empty).Trim();
            _settings.StartWithWindows = _startWithWindowsCheck.Checked;
            _settings.Save(_paths.SettingsPath);
        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_exitRequested && _settings.CloseToTray && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideToTray(showBalloon: true);
                return;
            }

            _isClosing = true;
            _persistTimer.Stop();
            _syncTimer.Stop();
            PersistSettings();
            _session.Dispose();
            _tray.Dispose();
        }

        private void SetStatus(string message, bool error = false)
        {
            _statusLabel.ForeColor = error ? Color.Salmon : Color.Gainsboro;
            _statusLabel.Text = message;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _persistTimer.Dispose();
                _syncTimer.Dispose();
                _session.Dispose();
                _tray.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
