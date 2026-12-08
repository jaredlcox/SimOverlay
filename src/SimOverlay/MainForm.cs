using System;
using System.Drawing;
using System.Windows.Forms;
using SimOverlay.Core;

namespace SimOverlay
{
    public sealed class MainForm : Form
    {
        private readonly AppPaths _paths;
        private readonly Label _versionLabel;
        private readonly Label _browserLabel;
        private readonly Label _statusLabel;
        private readonly TextBox _urlBox;
        private readonly Button _launchButton;
        private readonly Button _refreshButton;

        public MainForm()
        {
            _paths = new AppPaths();
            _paths.EnsureUserDirectories();

            Text = "SimOverlay";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = true;
            ClientSize = new Size(520, 260);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

            var title = new Label
            {
                AutoSize = false,
                Text = "SimOverlay",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point),
                Location = new Point(16, 16),
                Size = new Size(480, 32)
            };

            _versionLabel = new Label
            {
                AutoSize = false,
                Location = new Point(16, 56),
                Size = new Size(480, 20),
                Text = "Version: " + AppVersion.FromExecutingAssembly()
            };

            _browserLabel = new Label
            {
                AutoSize = false,
                Location = new Point(16, 80),
                Size = new Size(480, 40),
                Text = string.Empty
            };

            var urlCaption = new Label
            {
                AutoSize = true,
                Text = "Smoke-test URL",
                Location = new Point(16, 128)
            };

            _urlBox = new TextBox
            {
                Location = new Point(16, 148),
                Size = new Size(480, 23),
                Text = "https://example.com"
            };

            _launchButton = new Button
            {
                Text = "Launch browser (app mode)",
                Location = new Point(16, 186),
                Size = new Size(200, 28)
            };
            _launchButton.Click += OnLaunchClick;

            _refreshButton = new Button
            {
                Text = "Refresh browser detection",
                Location = new Point(228, 186),
                Size = new Size(180, 28)
            };
            _refreshButton.Click += (s, e) => RefreshBrowserLabel();

            _statusLabel = new Label
            {
                AutoSize = false,
                Location = new Point(16, 224),
                Size = new Size(480, 24),
                ForeColor = Color.DimGray,
                Text = "Phase 0 smoke shell — overlay features arrive in Phase 1."
            };

            Controls.Add(title);
            Controls.Add(_versionLabel);
            Controls.Add(_browserLabel);
            Controls.Add(urlCaption);
            Controls.Add(_urlBox);
            Controls.Add(_launchButton);
            Controls.Add(_refreshButton);
            Controls.Add(_statusLabel);

            RefreshBrowserLabel();
        }

        private void RefreshBrowserLabel()
        {
            var launcher = new BrowserLauncher(_paths);
            var browser = launcher.FindPreferredBrowser();
            if (browser == null)
            {
                _browserLabel.Text = "Browser: not found (install Edge or Chrome)";
                _launchButton.Enabled = false;
            }
            else
            {
                _browserLabel.Text = "Browser: " + browser.Name + Environment.NewLine + browser.ExecutablePath;
                _launchButton.Enabled = true;
            }
        }

        private void OnLaunchClick(object sender, EventArgs e)
        {
            try
            {
                var launcher = new BrowserLauncher(_paths);
                launcher.StartAppMode(_urlBox.Text.Trim());
                _statusLabel.ForeColor = Color.DarkGreen;
                _statusLabel.Text = "Launched Chromium app mode using profile: " + _paths.BrowserProfileDirectory;
            }
            catch (Exception ex)
            {
                _statusLabel.ForeColor = Color.Firebrick;
                _statusLabel.Text = "Launch failed: " + ex.Message;
                MessageBox.Show(this, ex.Message, "SimOverlay", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
