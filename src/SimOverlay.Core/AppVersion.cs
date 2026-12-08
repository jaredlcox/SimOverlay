using System;
using System.Reflection;
using System.Text.RegularExpressions;

namespace SimOverlay.Core
{
    public sealed class AppVersion : IComparable<AppVersion>, IEquatable<AppVersion>
    {
        private static readonly Regex SemVerPattern = new Regex(
            @"^(?<major>\d+)\.(?<minor>\d+)\.(?<patch>\d+)(?:[-+].*)?$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public AppVersion(int major, int minor, int patch)
        {
            if (major < 0) throw new ArgumentOutOfRangeException(nameof(major));
            if (minor < 0) throw new ArgumentOutOfRangeException(nameof(minor));
            if (patch < 0) throw new ArgumentOutOfRangeException(nameof(patch));

            Major = major;
            Minor = minor;
            Patch = patch;
        }

        public int Major { get; }
        public int Minor { get; }
        public int Patch { get; }

        public static AppVersion Parse(string text)
        {
            AppVersion version;
            if (!TryParse(text, out version))
            {
                throw new FormatException("Invalid semantic version: " + text);
            }

            return version;
        }

        public static bool TryParse(string text, out AppVersion version)
        {
            version = null;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            var match = SemVerPattern.Match(text.Trim());
            if (!match.Success)
            {
                return false;
            }

            version = new AppVersion(
                int.Parse(match.Groups["major"].Value),
                int.Parse(match.Groups["minor"].Value),
                int.Parse(match.Groups["patch"].Value));
            return true;
        }

        public static AppVersion FromExecutingAssembly()
        {
            var asm = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
            var info = asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
            if (info != null)
            {
                AppVersion parsed;
                if (TryParse(info.InformationalVersion, out parsed))
                {
                    return parsed;
                }
            }

            var v = asm.GetName().Version ?? new Version(0, 0, 0, 0);
            return new AppVersion(v.Major, v.Minor, Math.Max(v.Build, 0));
        }

        public int CompareTo(AppVersion other)
        {
            if (ReferenceEquals(other, null))
            {
                return 1;
            }

            var major = Major.CompareTo(other.Major);
            if (major != 0) return major;
            var minor = Minor.CompareTo(other.Minor);
            if (minor != 0) return minor;
            return Patch.CompareTo(other.Patch);
        }

        public bool Equals(AppVersion other)
        {
            return CompareTo(other) == 0;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as AppVersion);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (Major * 397) ^ (Minor * 31) ^ Patch;
            }
        }

        public override string ToString()
        {
            return Major + "." + Minor + "." + Patch;
        }

        public static bool operator >(AppVersion left, AppVersion right)
        {
            return left.CompareTo(right) > 0;
        }

        public static bool operator <(AppVersion left, AppVersion right)
        {
            return left.CompareTo(right) < 0;
        }

        public static bool operator >=(AppVersion left, AppVersion right)
        {
            return left.CompareTo(right) >= 0;
        }

        public static bool operator <=(AppVersion left, AppVersion right)
        {
            return left.CompareTo(right) <= 0;
        }
    }
}
