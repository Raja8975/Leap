using System;
using System.Collections.Generic;
using System.Linq;

namespace Leap.Core
{
    /// <summary>A package a project uses, from any ecosystem, with where it is declared (for the line shown to the user).</summary>
    public sealed class PackageRef
    {
        public PackageRef(string ecosystem, string name, string version, string file, int line)
        {
            Ecosystem = ecosystem; Name = name; Version = version; File = file; Line = line;
        }

        public string Ecosystem { get; }
        public string Name { get; }

        /// <summary>Exact version when known (lock file / assets file), else the declared range ("^3.4.1").</summary>
        public string Version { get; }

        public string File { get; }
        public int Line { get; }
    }

    /// <summary>Matches package rules (package-replaced, package-version) against packages. Shared by CLI and IDE.</summary>
    public static class PackageRules
    {
        public static IEnumerable<(Rule Rule, PackageRef Package)> Match(IEnumerable<Rule> rules, IEnumerable<PackageRef> packages)
        {
            var byName = packages.GroupBy(p => p.Ecosystem + "|" + p.Name, StringComparer.OrdinalIgnoreCase)
                                 .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
            foreach (var rule in rules.Where(r => r.IsPackageRule && r.Package != null))
            {
                if (!byName.TryGetValue(rule.Ecosystem + "|" + rule.Package, out var package)) continue;
                if (!rule.AppliesToVersion(package.Version)) continue;
                yield return (rule, package);
            }
        }

        /// <summary>The finding text for a version rule includes the version found, e.g. "(found 1.12.4)".</summary>
        public static string Describe(Rule rule, PackageRef package) =>
            rule.Kind == RuleKinds.PackageVersion && package.Version.Length > 0
                ? rule.Message + " (found " + package.Version + ")"
                : rule.Message;
    }

    /// <summary>
    /// Reads npm dependencies from package.json, with exact versions from package-lock.json (lockfile v2/v3) when present.
    /// Used for Angular, AngularJS, React, jQuery and any other front-end packages in a .NET solution.
    /// </summary>
    public static class NpmManifest
    {
        private static readonly string[] Sections = { "dependencies", "devDependencies", "peerDependencies", "optionalDependencies" };

        /// <exception cref="FormatException">package.json is not valid JSON (message has line and column).</exception>
        public static List<PackageRef> Read(string packageJsonPath, string packageJson, string? packageLock)
        {
            var result = new List<PackageRef>();
            if (!(MiniJson.Parse(packageJson) is Dictionary<string, object?> root)) return result;

            var exact = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrWhiteSpace(packageLock))
            {
                try
                {
                    if (MiniJson.Parse(packageLock!) is Dictionary<string, object?> lockRoot &&
                        lockRoot.TryGetValue("packages", out var p) && p is Dictionary<string, object?> packages)
                    {
                        foreach (var kv in packages)
                        {
                            const string prefix = "node_modules/";
                            if (!kv.Key.StartsWith(prefix, StringComparison.Ordinal) || kv.Key.IndexOf("/node_modules/", prefix.Length, StringComparison.Ordinal) >= 0) continue;
                            if (kv.Value is Dictionary<string, object?> info && info.TryGetValue("version", out var v) && v is string version)
                                exact[kv.Key.Substring(prefix.Length)] = version;
                        }
                    }
                }
                catch (FormatException)
                {
                    // A broken lock file is not fatal: the declared ranges from package.json are used instead.
                }
            }

            var lines = packageJson.Split('\n');
            foreach (var section in Sections)
            {
                if (!root.TryGetValue(section, out var s) || !(s is Dictionary<string, object?> deps)) continue;
                foreach (var kv in deps)
                {
                    var declared = kv.Value as string ?? "";
                    var version = exact.TryGetValue(kv.Key, out var e) ? e : declared;
                    result.Add(new PackageRef(Ecosystems.Npm, kv.Key, version, packageJsonPath, LineOf(lines, "\"" + kv.Key + "\"")));
                }
            }
            return result;
        }

        public static bool IsManifest(string path) =>
            string.Equals(System.IO.Path.GetFileName(path), "package.json", StringComparison.OrdinalIgnoreCase);

        internal static int LineOf(string[] lines, string text)
        {
            for (int i = 0; i < lines.Length; i++)
                if (lines[i].IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0) return i + 1;
            return 1;
        }
    }
}
