using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace Leap.Core
{
    /// <summary>
    /// Every version Leap exposes, in one place (policy: VERSIONING.md).
    /// <list type="bullet">
    /// <item><b>Product</b> follows SemVer 2.0 (MAJOR.MINOR.PATCH[-prerelease][+commit]) and is set once, in eng/Versions.props.</item>
    /// <item><b>File formats</b> (leap.json, *.rules.json, reports, logs) carry their own MAJOR.MINOR schema version, so a newer
    /// Leap keeps reading older files and an older Leap says clearly when a file needs a newer Leap.</item>
    /// </list>
    /// </summary>
    public static class LeapVersion
    {
        /// <summary>leap.json. Bump MINOR for a new optional setting, MAJOR when a setting changes meaning or is removed.</summary>
        public static readonly SchemaVersion ConfigSchema = new SchemaVersion(1, 0);

        /// <summary>*.rules.json. Bump MINOR for a new optional field or rule kind, MAJOR for an incompatible change.</summary>
        public static readonly SchemaVersion RulesSchema = new SchemaVersion(1, 1); // 1.1: html-element, text-pattern, script-library, package-version, ecosystem, languages

        /// <summary>JSON report (and the Leap-specific properties in SARIF).</summary>
        public static readonly SchemaVersion ReportSchema = new SchemaVersion(1, 0);

        /// <summary>Diagnostic log layout, so support tooling can parse logs from any version.</summary>
        public static readonly SchemaVersion LogFormat = new SchemaVersion(1, 0);

        /// <summary>Full informational version, e.g. "0.1.0-dev+3f2a1c9" (the commit is added by SourceLink when built from git).</summary>
        public static string Product
        {
            get
            {
                var attr = typeof(LeapVersion).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
                return string.IsNullOrEmpty(attr?.InformationalVersion) ? "0.0.0-unknown" : attr!.InformationalVersion;
            }
        }

        /// <summary>The SemVer without build metadata, e.g. "0.1.0-dev".</summary>
        public static string ProductShort
        {
            get
            {
                var full = Product;
                int plus = full.IndexOf('+');
                return plus < 0 ? full : full.Substring(0, plus);
            }
        }

        /// <summary>The source commit the build came from, or null.</summary>
        public static string? Commit
        {
            get
            {
                var full = Product;
                int plus = full.IndexOf('+');
                if (plus < 0 || plus == full.Length - 1) return null;
                var commit = full.Substring(plus + 1);
                return commit.Length > 12 ? commit.Substring(0, 12) : commit;
            }
        }

        /// <summary>
        /// Checks the "schemaVersion" a file declares against what this Leap understands. Never throws.
        /// Missing → treated as 1.0 (files written before versioning). Newer MINOR → read, unknown fields ignored, warning.
        /// Newer MAJOR → warning, and the file is skipped when <paramref name="skipOnNewerMajor"/> is true.
        /// </summary>
        /// <returns>false when the file must be skipped.</returns>
        public static bool CheckSchema(object? declared, SchemaVersion supported, string source, bool skipOnNewerMajor,
            ICollection<string> warnings, out SchemaVersion version)
        {
            version = new SchemaVersion(1, 0);
            if (declared == null) return true;

            if (!SchemaVersion.TryParse(declared, out var parsed))
            {
                warnings.Add(source + ": schemaVersion '" + declared + "' is not valid (expected something like \"" + supported +
                             "\"); reading it as 1.0.");
                return true;
            }
            version = parsed;

            if (parsed.Major > supported.Major)
            {
                if (skipOnNewerMajor)
                {
                    warnings.Add(source + ": written for a newer Leap (schema " + parsed + "; this Leap " + ProductShort + " reads up to " +
                                 supported.Major + ".x). File skipped. Update Leap to use it.");
                    return false;
                }
                warnings.Add(source + ": written for a newer Leap (schema " + parsed + "; this Leap reads " + supported +
                             "). Settings this Leap knows were applied; update Leap for the rest.");
                return true;
            }
            if (parsed.Major == supported.Major && parsed.Minor > supported.Minor)
            {
                warnings.Add(source + ": uses schema " + parsed + " (this Leap reads " + supported +
                             "). Newer fields are ignored; update Leap to use them.");
            }
            return true;
        }
    }

    /// <summary>A MAJOR.MINOR file-format version, written in files as "1.0".</summary>
    public readonly struct SchemaVersion : IComparable<SchemaVersion>, IEquatable<SchemaVersion>
    {
        public SchemaVersion(int major, int minor)
        {
            Major = major;
            Minor = minor;
        }

        public int Major { get; }
        public int Minor { get; }

        /// <summary>Accepts "1", "1.0", "1.2" or a JSON number (1 or 1.2).</summary>
        public static bool TryParse(object? value, out SchemaVersion version)
        {
            version = default;
            string? text = value as string;
            if (value is double d) text = d.ToString(CultureInfo.InvariantCulture);
            if (string.IsNullOrWhiteSpace(text)) return false;

            var parts = text!.Trim().Split('.');
            if (parts.Length > 2) return false;
            if (!int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var major)) return false;
            int minor = 0;
            if (parts.Length == 2 && !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out minor)) return false;

            version = new SchemaVersion(major, minor);
            return true;
        }

        public int CompareTo(SchemaVersion other) => Major != other.Major ? Major.CompareTo(other.Major) : Minor.CompareTo(other.Minor);
        public bool Equals(SchemaVersion other) => Major == other.Major && Minor == other.Minor;
        public override bool Equals(object? obj) => obj is SchemaVersion other && Equals(other);
        public override int GetHashCode() => Major * 397 ^ Minor;
        public override string ToString() => Major.ToString(CultureInfo.InvariantCulture) + "." + Minor.ToString(CultureInfo.InvariantCulture);
    }
}
