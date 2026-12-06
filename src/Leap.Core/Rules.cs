using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Leap.Core
{
    /// <summary>
    /// Kinds of rule Leap understands. A new kind is a MINOR rules-schema change (VERSIONING.md):
    /// an older Leap skips rules of a kind it does not know, with a warning.
    /// </summary>
    public static class RuleKinds
    {
        // C# (schema 1.0)
        public const string PackageReplaced = "package-replaced";
        public const string MemberReplaced = "member-replaced";
        public const string NamespaceMoved = "namespace-moved";

        // Web, database and package versions (schema 1.1)
        /// <summary>An HTML element / attribute pattern in HTML, Razor, Blazor, Web Forms or Angular templates.</summary>
        public const string HtmlElement = "html-element";
        /// <summary>A regular expression over any language (CSS, JS/TS, SQL, Razor, C#…), comments ignored.</summary>
        public const string TextPattern = "text-pattern";
        /// <summary>A script or stylesheet referenced by URL (CDN or path) below a safe version, e.g. jQuery &lt; 3.5.0.</summary>
        public const string ScriptLibrary = "script-library";
        /// <summary>A NuGet or npm package installed below a safe version (vulnerable or end of life).</summary>
        public const string PackageVersion = "package-version";

        public static readonly string[] All = { PackageReplaced, MemberReplaced, NamespaceMoved, HtmlElement, TextPattern, ScriptLibrary, PackageVersion };
    }

    /// <summary>Package ecosystems Leap reads.</summary>
    public static class Ecosystems
    {
        public const string NuGet = "nuget";
        public const string Npm = "npm";
        public static readonly string[] All = { NuGet, Npm };
    }

    /// <summary>Safety level shown with every suggestion.</summary>
    public static class Safety
    {
        public const string Equivalent = "equivalent";
        public const string Conditional = "conditional";
        public const string BehaviourChange = "behaviour-change";
        public const string Required = "required";

        public static readonly string[] All = { Equivalent, Conditional, BehaviourChange, Required };

        /// <summary>What the user reads instead of the internal word: plain advice they can act on.</summary>
        public static string Label(string? safety)
        {
            switch (safety)
            {
                case Equivalent: return "Same behaviour, safe to apply";
                case Conditional: return "Depends on your code, check it";
                case BehaviourChange: return "Works, but check the behaviour";
                default: return "Must fix before upgrading";
            }
        }

        /// <summary>One sentence explaining the label, for rule pages and `leap explain`.</summary>
        public static string Explain(string? safety)
        {
            switch (safety)
            {
                case Equivalent: return "The fix does the same thing as the old code. You can apply it without changing behaviour.";
                case Conditional: return "Whether this affects you depends on how your code uses it. Read the explanation and check your case.";
                case BehaviourChange: return "The fix works, but it behaves differently in some cases. Test the affected feature after applying it.";
                default: return "The old code will not compile or will fail at runtime after the upgrade, or it is a security risk. Fix it first.";
            }
        }
    }

    /// <summary>Where each rule's plain-language help page lives. Change the base once, when the repository URL is final.</summary>
    public static class LeapLinks
    {
        public const string RulePagesBase = "https://github.com/OWNER/leap/blob/main/docs/rules/";
        public static string RulePage(string ruleId) => RulePagesBase + ruleId + ".md";
    }

    /// <summary>One entry of a rule catalog (leap.rules.json).</summary>
    public sealed class Rule
    {
        internal static readonly TimeSpan RegexTimeout = TimeSpan.FromSeconds(1);

        public string Id { get; set; } = "";
        public string Kind { get; set; } = "";

        // Packages
        public string Ecosystem { get; set; } = Ecosystems.NuGet;
        public string? Package { get; set; }
        public string? Replacement { get; set; }
        public string? FromVersion { get; set; }
        public string? BelowVersion { get; set; }

        // C#
        public string? Member { get; set; }
        public string? ContainingType { get; set; }
        public bool MatchByNameWhenUnresolved { get; set; }
        public string? From { get; set; }
        public string? To { get; set; }

        // Web / text
        /// <summary>Element name, "a|b|c" alternatives, or "*" for any element.</summary>
        public string? Element { get; set; }
        /// <summary>Attributes that must be present; the value must match the regex ("" = any value).</summary>
        public Dictionary<string, string> When { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        /// <summary>Report only when this attribute is missing (e.g. "integrity").</summary>
        public string? Missing { get; set; }
        public string? Pattern { get; set; }
        /// <summary>Script library name as it appears in URLs, e.g. "jquery", "bootstrap", "angular".</summary>
        public string? Library { get; set; }
        /// <summary>Languages the rule applies to (see <see cref="FileLanguages"/>). Empty = the kind's default.</summary>
        public List<string> Languages { get; } = new List<string>();
        /// <summary>Optional file-name endings to narrow further, e.g. ".component.ts".</summary>
        public List<string> Files { get; } = new List<string>();

        public string Message { get; set; } = "";
        public string? Suggestion { get; set; }
        public string Safety { get; set; } = Core.Safety.Required;
        public string? Docs { get; set; }

        /// <summary>Optional example for help pages: the old code ...</summary>
        public string? Before { get; set; }
        /// <summary>... and the fixed code.</summary>
        public string? After { get; set; }

        /// <summary>Plain-language safety label, e.g. "Must fix before upgrading".</summary>
        public string SafetyLabel => Core.Safety.Label(Safety);

        /// <summary>Where the rule came from (file name), to make reported problems traceable.</summary>
        public string Source { get; set; } = "";

        internal Regex? CompiledPattern { get; set; }
        internal Dictionary<string, Regex> CompiledWhen { get; } = new Dictionary<string, Regex>(StringComparer.OrdinalIgnoreCase);
        internal Regex? CompiledLibrary { get; set; }
        internal HashSet<string>? ElementNames { get; set; }

        /// <summary>The fix to show: the rule's own suggestion, or one built from its replacement / new namespace.</summary>
        public string? Fix =>
            Suggestion ?? (Replacement != null ? "use " + Replacement : To != null ? "using " + To + ";" : null);

        /// <summary>What happened, then "Do this instead", then the plain safety label: the whole message a user reads.</summary>
        public string FullMessage =>
            Message + (string.IsNullOrEmpty(Fix) ? "" : " Do this instead: " + Fix) + " (" + SafetyLabel + ")";

        public bool IsPackageRule => Kind == RuleKinds.PackageReplaced || Kind == RuleKinds.PackageVersion;
        public bool IsTextRule => Kind == RuleKinds.HtmlElement || Kind == RuleKinds.TextPattern || Kind == RuleKinds.ScriptLibrary;

        /// <summary>Does this rule look at files of this language and name?</summary>
        public bool AppliesTo(string language, string path)
        {
            var languages = Languages.Count > 0 ? (IList<string>)Languages : DefaultLanguages();
            if (!languages.Contains(language)) return false;
            if (Files.Count == 0) return true;
            return Files.Any(f => path.EndsWith(f, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Is the installed version inside [fromVersion, belowVersion)? Rules without a range match any version.</summary>
        public bool AppliesToVersion(string? installed)
        {
            if (BelowVersion == null && FromVersion == null) return true;
            if (!LooseVersion.TryParse(installed, out var v)) return false; // unknown version: do not guess
            if (BelowVersion != null && LooseVersion.TryParse(BelowVersion, out var below) && v.CompareTo(below) >= 0) return false;
            if (FromVersion != null && LooseVersion.TryParse(FromVersion, out var from) && v.CompareTo(from) < 0) return false;
            return true;
        }

        private IList<string> DefaultLanguages() =>
            Kind == RuleKinds.TextPattern ? FileLanguages.All : FileLanguages.MarkupLanguages;
    }

    /// <summary>All rules from one or more catalogs, indexed for fast lookup.</summary>
    public sealed class RuleCatalog
    {
        private readonly List<Rule> _rules = new List<Rule>();
        private readonly List<string> _warnings = new List<string>();

        public IReadOnlyList<Rule> Rules => _rules;

        /// <summary>Problems found while loading catalogs. Bad rules are skipped, never fatal, and always reported here.</summary>
        public IReadOnlyList<string> Warnings => _warnings;

        public IEnumerable<Rule> PackageRules => _rules.Where(r => r.IsPackageRule);
        public IEnumerable<Rule> MemberRules => _rules.Where(r => r.Kind == RuleKinds.MemberReplaced);
        public IEnumerable<Rule> NamespaceRules => _rules.Where(r => r.Kind == RuleKinds.NamespaceMoved);
        public IEnumerable<Rule> TextRules => _rules.Where(r => r.IsTextRule);

        /// <summary>
        /// Parses a catalog. Team rules loaded later override built-in rules with the same id + target.
        /// Throws <see cref="FormatException"/> only when the JSON itself is broken (message includes file, line and column).
        /// </summary>
        public void AddFromJson(string json, string source = "rules")
        {
            object? parsed;
            try
            {
                parsed = MiniJson.Parse(json);
            }
            catch (FormatException ex)
            {
                throw new FormatException(source + ": " + ex.Message, ex);
            }

            if (!(parsed is Dictionary<string, object?> root))
            {
                _warnings.Add(source + ": expected a JSON object at the top level; file ignored.");
                return;
            }

            // File-format version: "schemaVersion" (older files used "schema"). A file for a newer major version is skipped.
            object? declared = root.TryGetValue("schemaVersion", out var sv) ? sv : root.TryGetValue("schema", out var legacy) ? legacy : null;
            if (!LeapVersion.CheckSchema(declared, LeapVersion.RulesSchema, source, skipOnNewerMajor: true, _warnings, out _))
                return;

            if (!root.TryGetValue("rules", out var raw) || !(raw is List<object?> list))
            {
                _warnings.Add(source + ": no \"rules\" array found; file ignored.");
                return;
            }

            for (int index = 0; index < list.Count; index++)
            {
                string where = source + " rule #" + (index + 1);
                if (!(list[index] is Dictionary<string, object?> o))
                {
                    _warnings.Add(where + ": not a JSON object; skipped.");
                    continue;
                }

                var rule = new Rule
                {
                    Id = Str(o, "id") ?? "",
                    Kind = Str(o, "kind") ?? "",
                    Ecosystem = (Str(o, "ecosystem") ?? Ecosystems.NuGet).ToLowerInvariant(),
                    Package = Str(o, "package"),
                    Replacement = Str(o, "replacement"),
                    FromVersion = Str(o, "fromVersion"),
                    BelowVersion = Str(o, "belowVersion"),
                    Member = Str(o, "member"),
                    ContainingType = Str(o, "containingType"),
                    MatchByNameWhenUnresolved = o.TryGetValue("matchByNameWhenUnresolved", out var m) && m is bool b && b,
                    From = Str(o, "from"),
                    To = Str(o, "to"),
                    Element = Str(o, "element"),
                    Missing = Str(o, "missing"),
                    Pattern = Str(o, "pattern"),
                    Library = Str(o, "library"),
                    Message = Str(o, "message") ?? "",
                    Suggestion = Str(o, "suggestion"),
                    Safety = Str(o, "safety") ?? Core.Safety.Required,
                    Docs = Str(o, "docs"),
                    Before = Str(o, "before"),
                    After = Str(o, "after"),
                    Source = source,
                };
                if (o.TryGetValue("when", out var when) && when is Dictionary<string, object?> whenMap)
                    foreach (var kv in whenMap) rule.When[kv.Key] = kv.Value as string ?? "";
                foreach (var l in Strings(o, "languages")) rule.Languages.Add(l.ToLowerInvariant());
                foreach (var f in Strings(o, "files")) rule.Files.Add(f);
                if (rule.Id.Length > 0) where += " (" + rule.Id + ")";

                var problem = Validate(rule) ?? Compile(rule);
                if (problem != null)
                {
                    _warnings.Add(where + ": " + problem + "; skipped.");
                    continue;
                }
                if (Array.IndexOf(Core.Safety.All, rule.Safety) < 0)
                {
                    _warnings.Add(where + ": unknown safety '" + rule.Safety + "', using 'required'.");
                    rule.Safety = Core.Safety.Required;
                }

                // Same rule id + same target = the later catalog (the team's own rules) wins.
                _rules.RemoveAll(r => r.Id == rule.Id && Target(r) == Target(rule));
                _rules.Add(rule);
            }
        }

        public static RuleCatalog FromJson(params string[] catalogs)
        {
            var catalog = new RuleCatalog();
            for (int i = 0; i < catalogs.Length; i++) catalog.AddFromJson(catalogs[i], "catalog " + (i + 1));
            return catalog;
        }

        private static string? Validate(Rule r)
        {
            if (r.Id.Length == 0) return "missing \"id\"";
            if (r.Kind.Length == 0) return "missing \"kind\"";
            if (Array.IndexOf(RuleKinds.All, r.Kind) < 0) return "unknown kind '" + r.Kind + "' (this Leap knows: " + string.Join(", ", RuleKinds.All) + ")";
            if (r.Message.Length == 0) return "missing \"message\"";
            if (Array.IndexOf(Ecosystems.All, r.Ecosystem) < 0) return "unknown ecosystem '" + r.Ecosystem + "' (use: " + string.Join(", ", Ecosystems.All) + ")";
            foreach (var l in r.Languages)
                if (FileLanguages.All.IndexOf(l) < 0) return "unknown language '" + l + "' (use: " + string.Join(", ", FileLanguages.All) + ")";

            switch (r.Kind)
            {
                case RuleKinds.PackageReplaced:
                    if (string.IsNullOrEmpty(r.Package)) return "package-replaced needs \"package\"";
                    break;
                case RuleKinds.PackageVersion:
                    if (string.IsNullOrEmpty(r.Package)) return "package-version needs \"package\"";
                    if (string.IsNullOrEmpty(r.BelowVersion)) return "package-version needs \"belowVersion\"";
                    break;
                case RuleKinds.MemberReplaced:
                    if (string.IsNullOrEmpty(r.Member)) return "member-replaced needs \"member\"";
                    break;
                case RuleKinds.NamespaceMoved:
                    if (string.IsNullOrEmpty(r.From) || string.IsNullOrEmpty(r.To)) return "namespace-moved needs \"from\" and \"to\"";
                    break;
                case RuleKinds.HtmlElement:
                    if (string.IsNullOrEmpty(r.Element)) return "html-element needs \"element\" (a name, \"a|b\", or \"*\")";
                    if (r.Element == "*" && r.When.Count == 0 && r.Missing == null) return "html-element with \"*\" needs \"when\" or \"missing\"";
                    break;
                case RuleKinds.TextPattern:
                    if (string.IsNullOrEmpty(r.Pattern)) return "text-pattern needs \"pattern\"";
                    break;
                case RuleKinds.ScriptLibrary:
                    if (string.IsNullOrEmpty(r.Library)) return "script-library needs \"library\"";
                    if (string.IsNullOrEmpty(r.BelowVersion)) return "script-library needs \"belowVersion\"";
                    break;
            }

            if (r.BelowVersion != null && !LooseVersion.TryParse(r.BelowVersion, out _)) return "belowVersion '" + r.BelowVersion + "' is not a version";
            if (r.FromVersion != null && !LooseVersion.TryParse(r.FromVersion, out _)) return "fromVersion '" + r.FromVersion + "' is not a version";
            return null;
        }

        /// <summary>Compiles regular expressions once, with a timeout, so a bad team pattern can never hang a build.</summary>
        private static string? Compile(Rule r)
        {
            try
            {
                const RegexOptions options = RegexOptions.CultureInvariant; // interpreted: rules are parsed often inside the IDE, compiling would cost more than it saves
                if (r.Pattern != null) r.CompiledPattern = new Regex(r.Pattern, options, Rule.RegexTimeout);
                foreach (var kv in r.When)
                    r.CompiledWhen[kv.Key] = new Regex(kv.Value.Length == 0 ? "" : kv.Value, options | RegexOptions.IgnoreCase, Rule.RegexTimeout);
                if (r.Library != null)
                    r.CompiledLibrary = new Regex(@"(?<![a-z0-9])" + Regex.Escape(r.Library) + @"(?:[-/@.]|/v)v?(?<v>\d+\.\d+(?:\.\d+)?)",
                        options | RegexOptions.IgnoreCase, Rule.RegexTimeout);
                if (r.Element != null && r.Element != "*")
                    r.ElementNames = new HashSet<string>(r.Element.Split('|').Select(e => e.Trim()).Where(e => e.Length > 0), StringComparer.OrdinalIgnoreCase);
                return null;
            }
            catch (ArgumentException ex)
            {
                return "invalid regular expression (" + ex.Message + ")";
            }
        }

        private static string Target(Rule r) =>
            r.Kind + ":" + r.Ecosystem + ":" + (r.Package ?? r.From ?? r.Library ?? r.Pattern ?? r.Element ?? "") +
            ":" + (r.ContainingType ?? "") + "." + (r.Member ?? "") + ":" + (r.FromVersion ?? "") + ":" + string.Join(",", r.When.Keys);

        private static string? Str(Dictionary<string, object?> o, string key) =>
            o.TryGetValue(key, out var v) ? v as string : null;

        private static IEnumerable<string> Strings(Dictionary<string, object?> o, string key) =>
            o.TryGetValue(key, out var v) && v is List<object?> list ? list.OfType<string>() : Enumerable.Empty<string>();
    }
}
