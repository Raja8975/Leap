using System;
using System.Collections.Generic;
using System.Linq;

namespace Leap.Core
{
    /// <summary>
    /// Team settings from leap.json at the solution root. Every setting is optional;
    /// a missing file means "built-in defaults": all rules on, nothing fails the build, network off.
    /// Invalid values never stop Leap: they fall back to the default and are listed in <see cref="Warnings"/>.
    /// </summary>
    public sealed class LeapConfig
    {
        private static readonly string[] KnownKeys = { "rules", "disabled", "severity", "failOn", "exclude", "report", "privacy", "log", "schemaVersion", "$schema" };
        private static readonly string[] SeverityValues = { "error", "warning", "info", "hidden", "none" };
        private static readonly string[] FailOnValues = { "none", "required", "any" };
        private static readonly string[] TimeZoneValues = { "local", "utc" };
        private static readonly string[] NetworkValues = { "off", "mirror", "public" };

        /// <summary>Extra rule catalogs (team or company rules), relative to leap.json.</summary>
        public List<string> RuleFiles { get; } = new List<string>();

        /// <summary>Rule ids switched off, e.g. "LEAP321".</summary>
        public HashSet<string> Disabled { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Per-rule severity: "error" | "warning" | "info" | "hidden" | "none".</summary>
        public Dictionary<string, string> Severity { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>What fails a CI build: "none" | "required" | "any".</summary>
        public string FailOn { get; set; } = "none";

        /// <summary>Path fragments to skip, e.g. "/Migrations/".</summary>
        public List<string> Exclude { get; } = new List<string>
        {
            "/bin/", "/obj/", "/node_modules/", "/bower_components/", "/wwwroot/lib/", "/dist/", "/.angular/", "/.git/", "/.vs/",
        };

        /// <summary>File-format version declared in leap.json (1.0 when not given).</summary>
        public SchemaVersion SchemaVersion { get; private set; } = new SchemaVersion(1, 0);

        /// <summary>How times are written in logs and reports. Default: DD-MM-YYYY, 24-hour clock.</summary>
        public string TimestampFormat { get; set; } = LeapTime.DefaultFormat;

        /// <summary>"local" (default, offset written in the log header) or "utc".</summary>
        public string TimeZone { get; set; } = "local";

        public bool UseUtc => TimeZone == "utc";

        /// <summary>
        /// Report format for the CLI: "text" | "json" | "sarif" built in. Validated by the CLI against the
        /// registered report writers, so a new format never needs a change here.
        /// </summary>
        public string ReportFormat { get; set; } = "text";

        /// <summary>
        /// Network mode. Phase 1 never opens a network connection whatever this says;
        /// the setting exists so later phases (vulnerability data) stay opt-in: "off" | "mirror" | "public".
        /// </summary>
        public string Network { get; set; } = "off";

        /// <summary>Telemetry is always off in Phase 1 and must be opted into explicitly in later phases.</summary>
        public bool Telemetry { get; set; }

        /// <summary>Problems found in leap.json. Shown to the user; never fatal.</summary>
        public List<string> Warnings { get; } = new List<string>();

        public bool IsEnabled(string ruleId) => !Disabled.Contains(ruleId) && SeverityOf(ruleId, "warning") != "none";

        public string SeverityOf(string ruleId, string fallback) =>
            Severity.TryGetValue(ruleId, out var s) ? s.ToLowerInvariant() : fallback;

        public bool IsExcluded(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            var p = path.Replace('\\', '/');
            return Exclude.Any(e => p.IndexOf(e.Replace('\\', '/'), StringComparison.OrdinalIgnoreCase) >= 0);
        }

        /// <summary>
        /// Parses leap.json. Throws <see cref="FormatException"/> only when the JSON itself is broken
        /// (message includes the file, line and column); every other problem becomes a warning.
        /// </summary>
        public static LeapConfig Parse(string? json, string source = "leap.json")
        {
            var config = new LeapConfig();
            if (string.IsNullOrWhiteSpace(json)) return config;

            object? parsed;
            try
            {
                parsed = MiniJson.Parse(json!);
            }
            catch (FormatException ex)
            {
                throw new FormatException(source + ": " + ex.Message, ex);
            }

            if (!(parsed is Dictionary<string, object?> root))
            {
                config.Warnings.Add(source + ": expected a JSON object at the top level; defaults used.");
                return config;
            }

            root.TryGetValue("schemaVersion", out var declared);
            LeapVersion.CheckSchema(declared, LeapVersion.ConfigSchema, source, skipOnNewerMajor: false, config.Warnings, out var version);
            config.SchemaVersion = version;

            foreach (var key in root.Keys.Where(k => Array.IndexOf(KnownKeys, k) < 0))
                config.Warnings.Add(source + ": unknown setting \"" + key + "\" ignored (check spelling).");

            foreach (var s in Strings(root, "rules", source, config)) config.RuleFiles.Add(s);
            foreach (var s in Strings(root, "disabled", source, config)) config.Disabled.Add(s);
            foreach (var s in Strings(root, "exclude", source, config)) config.Exclude.Add(s);

            if (root.TryGetValue("severity", out var sev))
            {
                if (sev is Dictionary<string, object?> sevMap)
                {
                    foreach (var kv in sevMap)
                    {
                        var level = (kv.Value as string)?.ToLowerInvariant();
                        if (level != null && Array.IndexOf(SeverityValues, level) >= 0) config.Severity[kv.Key] = level;
                        else config.Warnings.Add(source + ": severity for " + kv.Key + " must be one of " + string.Join(", ", SeverityValues) + "; ignored.");
                    }
                }
                else config.Warnings.Add(source + ": \"severity\" must be an object like { \"LEAP301\": \"error\" }; ignored.");
            }

            config.FailOn = Choice(root, "failOn", FailOnValues, config.FailOn, source, config);

            if (root.TryGetValue("report", out var r) && r is Dictionary<string, object?> report && report.TryGetValue("format", out var f))
            {
                if (f is string format && format.Trim().Length > 0) config.ReportFormat = format.Trim().ToLowerInvariant();
                else config.Warnings.Add(source + ": report.format must be a name like \"text\", \"json\" or \"sarif\"; using 'text'.");
            }

            if (root.TryGetValue("log", out var l))
            {
                if (l is Dictionary<string, object?> log)
                {
                    if (log.TryGetValue("timestampFormat", out var tf))
                    {
                        if (tf is string pattern && LeapTime.IsValidFormat(pattern)) config.TimestampFormat = pattern;
                        else config.Warnings.Add(source + ": log.timestampFormat is not a valid date/time pattern; using '" + LeapTime.DefaultFormat + "'.");
                    }
                    config.TimeZone = Choice(log, "timeZone", TimeZoneValues, config.TimeZone, source + " log", config);
                }
                else config.Warnings.Add(source + ": \"log\" must be an object like { \"timestampFormat\": \"dd-MM-yyyy HH:mm:ss\" }; ignored.");
            }

            if (root.TryGetValue("privacy", out var p) && p is Dictionary<string, object?> privacy)
            {
                config.Network = Choice(privacy, "network", NetworkValues, config.Network, source + " privacy", config);
                if (privacy.TryGetValue("telemetry", out var t))
                {
                    if (t is bool tel) config.Telemetry = tel;
                    else config.Warnings.Add(source + ": privacy.telemetry must be true or false; kept false.");
                }
            }
            return config;
        }

        private static string Choice(Dictionary<string, object?> o, string key, string[] allowed, string fallback, string source, LeapConfig config)
        {
            if (!o.TryGetValue(key, out var v)) return fallback;
            var value = (v as string)?.ToLowerInvariant();
            if (value != null && Array.IndexOf(allowed, value) >= 0) return value;
            config.Warnings.Add(source + ": \"" + key + "\" must be one of " + string.Join(", ", allowed) + "; using '" + fallback + "'.");
            return fallback;
        }

        private static IEnumerable<string> Strings(Dictionary<string, object?> o, string key, string source, LeapConfig config)
        {
            if (!o.TryGetValue(key, out var v)) return Enumerable.Empty<string>();
            if (v is List<object?> list) return list.OfType<string>().ToList();
            config.Warnings.Add(source + ": \"" + key + "\" must be an array of strings; ignored.");
            return Enumerable.Empty<string>();
        }
    }
}
