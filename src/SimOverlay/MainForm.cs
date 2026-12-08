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
        private readonly Timer _persistTimer;
        private readonly Timer _syncTimer;

        private readonly Panel _toolbar;
        private readonly TextBox _urlBox;
        private readonly Button _launchButton;
        private readonly Button _stopButton;
        private readonly CheckBox _topMostCheck;
        private readonly Label _statusLabel;
        private readonly Panel _contentPanel;
        private readonly Label _contentHint;

        private bool _suspendPersist;
        private bool _isClosing;

        public MainForm()
        {
            _paths = new AppPaths();
            _paths.EnsureUserDirectories();
            _settings = AppSettings.Load(_paths.SettingsPath);
            _launcher = new BrowserLauncher(_paths);
            _session = new BrowserSession(_launcher);

            Text = "SimOverlay";
            Name = "SimOverlayMain";
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimumSize = new Size(480, 360);
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = true;
            KeyPreview = true;

            _toolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 72,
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
                Location = new Point(380, 8),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Checked = _settings.AlwaysOnTop
            };
            _topMostCheck.CheckedChanged += OnTopMostChanged;

            _toolbar.Controls.Add(title);
            _toolbar.Controls.Add(_urlBox);
            _toolbar.Controls.Add(_launchButton);
            _toolbar.Controls.Add(_stopButton);
            _toolbar.Controls.Add(_topMostCheck);
            _toolbar.Resize += (s, e) => LayoutToolbar();

            _contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(24, 26, 28),
                Padding = new Padding(0)
            };

            _contentHint = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(180, 180, 180),
                Text = "Browser content aligns to this area." + Environment.NewLine +
                       "Enter a URL and click Open." + Environment.NewLine + Environment.NewLine +
                       "Drag and resize this window; position is saved automatically."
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

            Load += OnFormLoad;
            LocationChanged += (s, e) => SchedulePersist();
            SizeChanged += (s, e) =>
            {
                SchedulePersist();
                SyncBrowserWindow();
            };
            FormClosing += OnFormClosing;
            KeyDown += OnKeyDown;

            LayoutToolbar();
            RefreshBrowserAvailability();
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            ApplyRestoredBounds();
            TopMost = _settings.AlwaysOnTop;
            WindowZOrder.SetAlwaysOnTop(Handle, _settings.AlwaysOnTop);
            SetStatus("Overlay ready. aboutGOLF coexistence is unverified on bay hardware.");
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
            _topMostCheck.Left = Math.Max(200, _launchButton.Left - 8 - _topMostCheck.Width);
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
            if (_isClosing || !_session.IsRunning)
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
            TopMost = _topMostCheck.Checked;
            WindowZOrder.SetAlwaysOnTop(Handle, _topMostCheck.Checked);
            _settings.AlwaysOnTop = _topMostCheck.Checked;
            SyncBrowserWindow();
            PersistSettings();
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

            if (WindowState != FormWindowState.Normal)
            {
                return;
            }

            _settings.WindowX = Left;
            _settings.WindowY = Top;
            _settings.WindowWidth = Width;
            _settings.WindowHeight = Height;
            _settings.AlwaysOnTop = _topMostCheck.Checked;
            _settings.LastUrl = (_urlBox.Text ?? string.Empty).Trim();

            var screen = Screen.FromControl(this);
            _settings.MonitorDeviceName = screen != null ? screen.DeviceName : null;
            _settings.Save(_paths.SettingsPath);
        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            _isClosing = true;
            _persistTimer.Stop();
            _syncTimer.Stop();
            PersistSettings();
            // Leave the browser running so an accidental close of the host does not kill media.
            _session.Dispose();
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
            }

            base.Dispose(disposing);
        }
    }
}
