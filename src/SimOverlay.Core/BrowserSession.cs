using System;
using System.Diagnostics;
using System.Threading;

namespace SimOverlay.Core
{
    /// <summary>
    /// Owns a Chromium app-mode process and keeps its window aligned to overlay bounds.
    /// </summary>
    public sealed class BrowserSession : IDisposable
    {
        private readonly BrowserLauncher _launcher;
        private Process _process;
        private IntPtr _windowHandle = IntPtr.Zero;
        private bool _disposed;

        public BrowserSession(BrowserLauncher launcher)
        {
            _launcher = launcher ?? throw new ArgumentNullException(nameof(launcher));
        }

        public bool IsRunning
        {
            get
            {
                try
                {
                    return _process != null && !_process.HasExited;
                }
                catch
                {
                    return false;
                }
            }
        }

        public IntPtr WindowHandle
        {
            get { return _windowHandle; }
        }

        public int ProcessId
        {
            get { return _process == null ? 0 : _process.Id; }
        }

        public void Start(string url, ScreenRect contentBounds, bool alwaysOnTop, int opacityPercent = 100, bool clickThrough = false)
        {
            ThrowIfDisposed();
            Stop(closeBrowser: true);

            _process = _launcher.StartAppMode(url, null, contentBounds);
            if (_process == null)
            {
                throw new InvalidOperationException("Failed to start the browser process.");
            }

            if (!TryAttachWindow(TimeSpan.FromSeconds(8)))
            {
                return;
            }

            SyncBounds(contentBounds, alwaysOnTop, opacityPercent, clickThrough);
        }

        public bool TryAttachWindow(TimeSpan timeout)
        {
            ThrowIfDisposed();
            if (!IsRunning)
            {
                return false;
            }

            var deadline = DateTime.UtcNow + timeout;
            while (DateTime.UtcNow <= deadline)
            {
                var handle = BrowserWindowLocator.FindMainWindow(_process.Id);
                if (handle != IntPtr.Zero)
                {
                    _windowHandle = handle;
                    return true;
                }

                Thread.Sleep(150);
            }

            return false;
        }

        public bool SyncBounds(ScreenRect contentBounds, bool alwaysOnTop, int opacityPercent = 100, bool clickThrough = false)
        {
            ThrowIfDisposed();
            if (!IsRunning)
            {
                return false;
            }

            if (_windowHandle == IntPtr.Zero || !NativeMethods.IsWindow(_windowHandle))
            {
                _windowHandle = BrowserWindowLocator.FindMainWindow(_process.Id);
            }

            if (_windowHandle == IntPtr.Zero)
            {
                return false;
            }

            WindowZOrder.MoveResize(_windowHandle, contentBounds, activate: false);
            WindowZOrder.SetAlwaysOnTop(_windowHandle, alwaysOnTop);
            WindowStyleHelper.SetOpacity(_windowHandle, opacityPercent);
            WindowStyleHelper.SetClickThrough(_windowHandle, clickThrough);
            return true;
        }

        public void Stop(bool closeBrowser)
        {
            if (_process == null)
            {
                _windowHandle = IntPtr.Zero;
                return;
            }

            try
            {
                if (closeBrowser && !_process.HasExited)
                {
                    if (!_process.CloseMainWindow())
                    {
                        _process.Kill();
                    }
                    else if (!_process.WaitForExit(2000))
                    {
                        _process.Kill();
                    }
                }
            }
            catch
            {
                // Best effort.
            }
            finally
            {
                try { _process.Dispose(); } catch { }
                _process = null;
                _windowHandle = IntPtr.Zero;
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            Stop(closeBrowser: false);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(BrowserSession));
            }
        }
    }
}
