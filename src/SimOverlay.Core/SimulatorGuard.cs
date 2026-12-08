using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace SimOverlay.Core
{
    /// <summary>
    /// Detects known golf simulator processes so updates are not applied mid-session.
    /// Process names are stubs for Phase 0 and will be refined in Phase 5.
    /// </summary>
    public sealed class SimulatorGuard
    {
        private readonly Func<IEnumerable<string>> _processNameProvider;

        public static readonly string[] DefaultProcessNames =
        {
            "aboutGOLF",
            "AboutGolf",
            "GSPro",
            "E6Connect",
            "E6",
            "TrackMan",
            "Trackman"
        };

        public SimulatorGuard(IEnumerable<string> processNames = null, Func<IEnumerable<string>> processNameProvider = null)
        {
            ProcessNames = (processNames ?? DefaultProcessNames)
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Select(n => n.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            _processNameProvider = processNameProvider ?? (() =>
                Process.GetProcesses().Select(p =>
                {
                    try
                    {
                        return p.ProcessName;
                    }
                    catch
                    {
                        return null;
                    }
                }).Where(n => n != null));
        }

        public IReadOnlyList<string> ProcessNames { get; }

        public bool IsSimulatorRunning()
        {
            return GetRunningSimulatorProcessNames().Count > 0;
        }

        public IReadOnlyList<string> GetRunningSimulatorProcessNames()
        {
            var running = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var name in _processNameProvider())
            {
                if (ProcessNames.Any(known => string.Equals(known, name, StringComparison.OrdinalIgnoreCase)))
                {
                    running.Add(name);
                }
            }

            return running.OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToList();
        }
    }
}
