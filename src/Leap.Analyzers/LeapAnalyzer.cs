using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Threading;
using Leap.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace Leap.Analyzers
{
    /// <summary>
    /// Leap inside the IDE and the build: Visual Studio 2022 (any edition, 17.0+), Visual Studio 2026, Rider, VS Code (C# Dev Kit)
    /// and dotnet build / msbuild in CI. Built against Roslyn 4.0 so every Visual Studio 2022 can load it.
    /// <list type="bullet">
    /// <item>C#: removed APIs, moved namespaces, also inside Razor views and Blazor components (through the Razor-generated
    /// C#, mapped back to the .cshtml / .razor line).</item>
    /// <item>Web and SQL files handed over as AdditionalFiles (see build/Leap.props): HTML, Razor, Web Forms, CSS, JS/TS
    /// (Angular, AngularJS, React, jQuery), SQL scripts and package.json, using the same <see cref="TextRuleEngine"/> as the CLI.</item>
    /// </list>
    /// Every built-in rule has its own diagnostic id (LEAP604…) with a help link, so the Error List, .editorconfig severities and
    /// #pragma suppressions work like any other analyzer. Team rules appear as LEAP900.
    /// Reads AdditionalFiles only: no file system scanning, no network. Every callback is guarded (LEAP002).
    /// </summary>
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class LeapAnalyzer : DiagnosticAnalyzer
    {
        private const string Category = "Leap";
        private const string BuiltInResource = "Leap.Analyzers.leap.rules.json";

        public static readonly DiagnosticDescriptor TeamRule = new DiagnosticDescriptor(
            "LEAP900", "Team rule", "{0}", Category + ".Team", DiagnosticSeverity.Warning, isEnabledByDefault: true,
            description: "A rule defined in the team's own .rules.json file.");

        public static readonly DiagnosticDescriptor ConfigInvalid = new DiagnosticDescriptor(
            "LEAP001", "Leap configuration error", "Leap could not read '{0}': {1}", Category, DiagnosticSeverity.Warning, isEnabledByDefault: true,
            description: "leap.json, a .rules.json or a package.json file is not valid JSON. Leap keeps working with the other files.");

        public static readonly DiagnosticDescriptor InternalError = new DiagnosticDescriptor(
            "LEAP002", "Leap internal error",
            "Leap skipped one check here; your code is fine. {0} at {1}, {2}: {3}: {4}. Where in Leap: {5}. Leap {6}. Please report this message.",
            Category, DiagnosticSeverity.Warning, isEnabledByDefault: true,
            description: "An unexpected error inside Leap. Your code is not the cause. Leap skipped this check and continued. " +
                         "The message names the Leap class, method and line; the full stack is in the diagnostic's 'stackTrace' property.");

        public static readonly DiagnosticDescriptor ConfigWarning = new DiagnosticDescriptor(
            "LEAP003", "Leap configuration warning", "{0}", Category, DiagnosticSeverity.Info, isEnabledByDefault: true,
            description: "A setting or rule was skipped because it is incomplete, has an unknown value, or could not be applied to a file.");

        /// <summary>The built-in catalog shipped inside this DLL, so rules always match this Leap version.</summary>
        private static readonly Lazy<BuiltInRules> BuiltIn = new Lazy<BuiltInRules>(BuiltInRules.Load, LazyThreadSafetyMode.ExecutionAndPublication);

        /// <summary>Parsed settings + rules per distinct set of files (the IDE starts compilations often; parsing once is enough).</summary>
        private static readonly ConcurrentDictionary<string, Setup> SetupCache = new ConcurrentDictionary<string, Setup>(StringComparer.Ordinal);

        /// <summary>Diagnostic ids the namespace code fix (Ctrl+.) can repair.</summary>
        public static ImmutableArray<string> NamespaceFixableIds =>
            BuiltIn.Value.Catalog.NamespaceRules.Select(r => r.Id).Append(TeamRule.Id).Distinct().ToImmutableArray();

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
            ImmutableArray.Create(TeamRule, ConfigInvalid, InternalError, ConfigWarning).AddRange(BuiltIn.Value.Descriptors.Values);

        public override void Initialize(AnalysisContext context)
        {
            // Generated code is analysed only to see Razor views and Blazor components; other generated files are skipped below.
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
            context.EnableConcurrentExecution();
            context.RegisterCompilationStartAction(OnCompilationStart);
        }

        private static void OnCompilationStart(CompilationStartAnalysisContext start)
        {
            Setup setup;
            try
            {
                setup = LoadSetup(start.Options.AdditionalFiles, start.CancellationToken);
            }
            catch (Exception ex) when (!(ex is OperationCanceledException))
            {
                start.RegisterCompilationEndAction(end => end.ReportDiagnostic(Internal(Location.None, "LEAP-A100", "loading settings and rules", ex, new LeapConfig())));
                return;
            }

            var config = setup.Config;
            if (setup.Errors.Count > 0 || setup.Warnings.Count > 0)
            {
                start.RegisterCompilationEndAction(end =>
                {
                    foreach (var e in setup.Errors) end.ReportDiagnostic(Diagnostic.Create(ConfigInvalid, Location.None, e.File, e.Error));
                    foreach (var w in setup.Warnings) end.ReportDiagnostic(Diagnostic.Create(ConfigWarning, Location.None, w));
                });
            }

            var memberRules = setup.Catalog.MemberRules.Where(r => r.Member != null && config.IsEnabled(r.Id))
                .GroupBy(r => r.Member!, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.ToArray(), StringComparer.Ordinal);
            var namespaceRules = setup.Catalog.NamespaceRules.Where(r => r.From != null && config.IsEnabled(r.Id))
                .GroupBy(r => r.From!, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Last(), StringComparer.Ordinal);
            var textRules = setup.Catalog.TextRules.Where(r => config.IsEnabled(r.Id)).ToList();
            var npmRules = setup.Catalog.PackageRules.Where(r => r.Ecosystem == Ecosystems.Npm && config.IsEnabled(r.Id)).ToList();
            var csharpTextRules = textRules.Where(r => r.Kind == RuleKinds.TextPattern && r.AppliesTo(FileLanguages.CSharp, "x.cs")).ToList();

            var generated = new ConcurrentDictionary<SyntaxTree, TreeKind>();

            if (memberRules.Count > 0)
                start.RegisterSyntaxNodeAction(c => Guard(c, "identifier", config, () => AnalyzeIdentifier(c, memberRules, config, generated)), SyntaxKind.IdentifierName);
            if (namespaceRules.Count > 0)
                start.RegisterSyntaxNodeAction(c => Guard(c, "using", config, () => AnalyzeUsing(c, namespaceRules, config, generated)), SyntaxKind.UsingDirective);
            if (csharpTextRules.Count > 0)
                start.RegisterSyntaxTreeAction(c => GuardTree(c, config, () => AnalyzeCSharpText(c, csharpTextRules, config, generated)));
            if (textRules.Count > 0 || npmRules.Count > 0)
            {
                var seen = new ConcurrentDictionary<string, byte>(StringComparer.OrdinalIgnoreCase);
                start.RegisterAdditionalFileAction(c => GuardFile(c, config, () => AnalyzeFile(c, textRules, npmRules, config, seen)));
            }
        }

        // ── Settings and rules ───────────────────────────────────────────────────────────────

        private sealed class Setup
        {
            public RuleCatalog Catalog = new RuleCatalog();
            public LeapConfig Config = new LeapConfig();
            public readonly List<(string File, string Error)> Errors = new List<(string, string)>();
            public readonly List<string> Warnings = new List<string>();
        }

        private static Setup LoadSetup(ImmutableArray<AdditionalText> files, CancellationToken ct)
        {
            var inputs = new List<(string Path, string Text, bool IsConfig)>();
            var readErrors = new List<(string, string)>();
            foreach (var file in files)
            {
                var name = Path.GetFileName(file.Path);
                bool isConfig = string.Equals(name, "leap.json", StringComparison.OrdinalIgnoreCase);
                bool isRules = name.EndsWith(".rules.json", StringComparison.OrdinalIgnoreCase);
                if (!isConfig && !isRules) continue;
                try
                {
                    var text = file.GetText(ct)?.ToString();
                    if (text != null) inputs.Add((file.Path, text, isConfig));
                }
                catch (Exception ex) when (!(ex is OperationCanceledException))
                {
                    readErrors.Add((file.Path, ex.GetType().Name + ": " + ex.Message));
                }
            }

            var key = string.Join("|", inputs.OrderBy(i => i.Path, StringComparer.OrdinalIgnoreCase).Select(i => i.Path + ":" + i.Text.Length + ":" + i.Text.GetHashCode()));
            if (readErrors.Count == 0 && SetupCache.TryGetValue(key, out var cached)) return cached;

            var setup = new Setup();
            setup.Errors.AddRange(readErrors);
            var builtIn = BuiltIn.Value;
            if (builtIn.LoadError != null) setup.Errors.Add(("built-in leap.rules.json", builtIn.LoadError));
            else setup.Catalog.AddFromJson(builtIn.Json, "built-in leap.rules.json");

            foreach (var input in inputs.OrderBy(i => i.IsConfig ? 0 : 1).ThenBy(i => i.Path, StringComparer.OrdinalIgnoreCase))
            {
                try
                {
                    if (input.IsConfig) setup.Config = LeapConfig.Parse(input.Text, input.Path);
                    else setup.Catalog.AddFromJson(input.Text, input.Path);
                }
                catch (FormatException ex)
                {
                    setup.Errors.Add((input.Path, ex.Message));
                }
            }
            setup.Warnings.AddRange(setup.Config.Warnings.Concat(setup.Catalog.Warnings).Distinct());

            if (readErrors.Count == 0)
            {
                if (SetupCache.Count > 16) SetupCache.Clear();
                SetupCache[key] = setup;
            }
            return setup;
        }

        // ── C# (including Razor and Blazor through the generated code) ─────────────────────

        private enum TreeKind { User, Razor, OtherGenerated }

        private static TreeKind KindOf(SyntaxTree tree, ConcurrentDictionary<SyntaxTree, TreeKind> cache, CancellationToken ct) =>
            cache.GetOrAdd(tree, t =>
            {
                var path = t.FilePath ?? "";
                if (path.IndexOf("_cshtml", StringComparison.OrdinalIgnoreCase) >= 0 || path.IndexOf("_razor", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    path.EndsWith(".cshtml.g.cs", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".razor.g.cs", StringComparison.OrdinalIgnoreCase))
                    return TreeKind.Razor;
                if (path.EndsWith(".g.cs", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".g.i.cs", StringComparison.OrdinalIgnoreCase) ||
                    path.EndsWith(".designer.cs", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".generated.cs", StringComparison.OrdinalIgnoreCase))
                    return TreeKind.OtherGenerated;
                var header = t.GetRoot(ct).GetLeadingTrivia().ToString();
                return header.IndexOf("<auto-generated", StringComparison.OrdinalIgnoreCase) >= 0 ? TreeKind.OtherGenerated : TreeKind.User;
            });

        /// <summary>User code, or user-written code inside a Razor view / Blazor component (it has a #line mapping to the .cshtml/.razor).</summary>
        private static bool ShouldAnalyze(SyntaxNode node, ConcurrentDictionary<SyntaxTree, TreeKind> cache, CancellationToken ct)
        {
            switch (KindOf(node.SyntaxTree, cache, ct))
            {
                case TreeKind.User: return true;
                case TreeKind.Razor: return node.GetLocation().GetMappedLineSpan().HasMappedPath;
                default: return false;
            }
        }

        private static void AnalyzeIdentifier(SyntaxNodeAnalysisContext c, Dictionary<string, Rule[]> rules, LeapConfig config,
            ConcurrentDictionary<SyntaxTree, TreeKind> generated)
        {
            var node = (IdentifierNameSyntax)c.Node;
            if (!rules.TryGetValue(node.Identifier.ValueText, out var candidates)) return;
            if (!ShouldAnalyze(node, generated, c.CancellationToken)) return;
            if (config.IsExcluded(MappedPath(node))) return;

            var info = c.SemanticModel.GetSymbolInfo(node, c.CancellationToken);
            var symbol = info.Symbol ?? info.CandidateSymbols.FirstOrDefault();

            foreach (var rule in candidates)
            {
                if (!Matches(rule, symbol)) continue;
                var properties = ImmutableDictionary<string, string?>.Empty
                    .Add("ruleId", rule.Id).Add("ruleSource", rule.Source).Add("safety", rule.Safety)
                    .Add("suggestion", rule.Suggestion).Add("docs", rule.Docs);
                c.ReportDiagnostic(Create(rule, node.GetLocation(), config, properties, null));
                return; // one finding per usage
            }
        }

        private static bool Matches(Rule rule, ISymbol? symbol)
        {
            // Unresolved: typical right after an upgrade, when the old method no longer exists.
            if (symbol == null) return rule.MatchByNameWhenUnresolved;
            if (string.IsNullOrEmpty(rule.ContainingType)) return true;

            var containingType = symbol.ContainingType?.ToDisplayString();
            var containingNamespace = (symbol as INamedTypeSymbol)?.ContainingNamespace?.ToDisplayString()
                                      ?? symbol.ContainingNamespace?.ToDisplayString();
            return string.Equals(containingType, rule.ContainingType, StringComparison.Ordinal)
                || string.Equals(containingNamespace, rule.ContainingType, StringComparison.Ordinal)
                || rule.MatchByNameWhenUnresolved;
        }

        private static void AnalyzeUsing(SyntaxNodeAnalysisContext c, Dictionary<string, Rule> rules, LeapConfig config,
            ConcurrentDictionary<SyntaxTree, TreeKind> generated)
        {
            var node = (UsingDirectiveSyntax)c.Node;
            if (node.Name == null || !rules.TryGetValue(node.Name.ToString(), out var rule)) return;
            if (!ShouldAnalyze(node, generated, c.CancellationToken)) return;
            if (config.IsExcluded(MappedPath(node))) return;

            var properties = ImmutableDictionary<string, string?>.Empty
                .Add("ruleId", rule.Id).Add("ruleSource", rule.Source).Add("to", rule.To).Add("safety", rule.Safety);
            c.ReportDiagnostic(Create(rule, node.Name.GetLocation(), config, properties, null));
        }

        /// <summary>Text patterns for C# (e.g. SQL built by string concatenation), on user-written .cs files.</summary>
        private static void AnalyzeCSharpText(SyntaxTreeAnalysisContext c, List<Rule> rules, LeapConfig config,
            ConcurrentDictionary<SyntaxTree, TreeKind> generated)
        {
            var path = c.Tree.FilePath ?? "";
            if (!path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) || config.IsExcluded(path)) return;
            if (KindOf(c.Tree, generated, c.CancellationToken) != TreeKind.User) return;

            var text = c.Tree.GetText(c.CancellationToken);
            foreach (var m in TextRuleEngine.Scan(path, text.ToString(), rules))
                c.ReportDiagnostic(Create(m.Rule, Location.Create(c.Tree, new TextSpan(m.Start, m.Length)), config, Props(m.Rule), m.Detail));
        }

        // ── Web, SQL and package.json (AdditionalFiles) ──────────────────────────────────────

        private static void AnalyzeFile(AdditionalFileAnalysisContext c, List<Rule> textRules, List<Rule> npmRules, LeapConfig config,
            ConcurrentDictionary<string, byte> seen)
        {
            var path = c.AdditionalFile.Path;
            if (!seen.TryAdd(path, 0) || config.IsExcluded(path)) return;   // a file listed twice is reported once
            var isManifest = NpmManifest.IsManifest(path);
            if (!isManifest && FileLanguages.Of(path) == null) return;

            var source = c.AdditionalFile.GetText(c.CancellationToken);
            if (source == null) return;
            var text = source.ToString();

            if (isManifest)
            {
                if (npmRules.Count == 0) return;
                List<PackageRef> packages;
                try { packages = NpmManifest.Read(path, text, null); }
                catch (FormatException ex)
                {
                    c.ReportDiagnostic(Diagnostic.Create(ConfigInvalid, Location.None, path, ex.Message));
                    return;
                }
                foreach (var (rule, package) in PackageRules.Match(npmRules, packages))
                {
                    var line = source.Lines[Math.Min(Math.Max(package.Line - 1, 0), source.Lines.Count - 1)];
                    var location = Location.Create(path, line.Span, source.Lines.GetLinePositionSpan(line.Span));
                    var detail = rule.Kind == RuleKinds.PackageVersion && package.Version.Length > 0 ? package.Name + " " + package.Version : null;
                    c.ReportDiagnostic(Create(rule, location, config, Props(rule), detail));
                }
                return;
            }

            var matches = TextRuleEngine.Scan(path, text, textRules, includeRazorUsings: false,
                onRuleError: (rule, ex) => c.ReportDiagnostic(Diagnostic.Create(ConfigWarning, Location.None,
                    "Rule " + rule.Id + " (" + rule.Source + ") was skipped for " + Path.GetFileName(path) + ": " + ex.Message)));
            foreach (var m in matches)
            {
                var span = new TextSpan(m.Start, Math.Min(m.Length, Math.Max(0, text.Length - m.Start)));
                var location = Location.Create(path, span, source.Lines.GetLinePositionSpan(span));
                c.ReportDiagnostic(Create(m.Rule, location, config, Props(m.Rule), m.Detail));
            }
        }

        // ── Reporting ────────────────────────────────────────────────────────────────────────

        private static Diagnostic Create(Rule rule, Location location, LeapConfig config, ImmutableDictionary<string, string?> properties, string? detail)
        {
            var descriptor = BuiltIn.Value.Descriptors.TryGetValue(rule.Id, out var d) ? d : TeamRule;
            var severity = ToSeverity(config.SeverityOf(rule.Id, "warning"));
            // What happened → do this instead → plain safety label. The code (LEAP301) is only the link to more help.
            // "Leap:" first, so a Leap finding is told apart from compiler / IDE messages at a glance
            // (Error List, hover, VS Code Problems panel), together with the LEAP code in the Code column.
            // Plain text only (IDEs cannot show bold in diagnostics), so a play-style arrow (▶) marks Leap's rows when scanning a list.
            var prefix = descriptor == TeamRule ? "\u25B6 Leap (" + rule.Id + "): " : "\u25B6 Leap: ";
            var text = prefix + rule.Message + (detail != null ? " (found " + detail + ")" : "") +
                       (string.IsNullOrEmpty(rule.Fix) ? "" : " Do this instead: " + rule.Fix) +
                       " (" + rule.SafetyLabel + ")";
            return Diagnostic.Create(descriptor, location, severity, additionalLocations: null, properties, text);
        }

        private static ImmutableDictionary<string, string?> Props(Rule rule) =>
            ImmutableDictionary<string, string?>.Empty.Add("ruleId", rule.Id).Add("ruleSource", rule.Source)
                .Add("safety", rule.Safety).Add("suggestion", rule.Suggestion).Add("docs", rule.Docs);

        private static string MappedPath(SyntaxNode node)
        {
            var mapped = node.GetLocation().GetMappedLineSpan();
            return mapped.HasMappedPath ? mapped.Path : node.SyntaxTree.FilePath;
        }

        private static DiagnosticSeverity ToSeverity(string level)
        {
            switch (level)
            {
                case "error": return DiagnosticSeverity.Error;
                case "info": return DiagnosticSeverity.Info;
                case "hidden": return DiagnosticSeverity.Hidden;
                default: return DiagnosticSeverity.Warning;
            }
        }

        // ── Guards: Leap must never crash or slow down the IDE ──────────────────────────────

        private static void Guard(SyntaxNodeAnalysisContext c, string check, LeapConfig config, Action action)
        {
            try { action(); }
            catch (OperationCanceledException) { throw; } // normal when the user keeps typing
            catch (Exception ex)
            {
                var where = check + " check, " + Path.GetFileName(c.Node.SyntaxTree.FilePath) + " line " +
                            (c.Node.GetLocation().GetLineSpan().StartLinePosition.Line + 1);
                c.ReportDiagnostic(Internal(c.Node.GetLocation(), "LEAP-A200", where, ex, config));
            }
        }

        private static void GuardTree(SyntaxTreeAnalysisContext c, LeapConfig config, Action action)
        {
            try { action(); }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex)
            {
                c.ReportDiagnostic(Internal(Location.Create(c.Tree, new TextSpan(0, 0)), "LEAP-A300", "C# text check, " + Path.GetFileName(c.Tree.FilePath), ex, config));
            }
        }

        private static void GuardFile(AdditionalFileAnalysisContext c, LeapConfig config, Action action)
        {
            try { action(); }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex)
            {
                c.ReportDiagnostic(Internal(Location.None, "LEAP-A400", "file check, " + Path.GetFileName(c.AdditionalFile.Path), ex, config));
            }
        }

        /// <summary>
        /// LEAP002 with time (DD-MM-YYYY HH:mm:ss by default), the Leap class / method / line, and the full stack
        /// (every frame as class | method | line) in the "stackTrace" property for tools and bug reports.
        /// </summary>
        private static Diagnostic Internal(Location location, string code, string where, Exception ex, LeapConfig config)
        {
            var details = ExceptionDetails.From(ex);
            var origin = details.LeapOrigin?.ToString() ?? "not available";
            var properties = ImmutableDictionary<string, string?>.Empty
                .Add("errorCode", code)
                .Add("leapVersion", LeapVersion.Product)
                .Add("class", details.LeapOrigin?.Class)
                .Add("method", details.LeapOrigin?.Method)
                .Add("line", details.LeapOrigin?.LineText)
                .Add("stackTrace", details.Format());
            return Diagnostic.Create(InternalError, location, properties,
                code, LeapTime.Format(SystemClock.Instance.Now, config.TimestampFormat, config.UseUtc), where,
                details.Type, details.Message, origin, LeapVersion.ProductShort);
        }

        // ── Built-in rules → one descriptor per rule id ──────────────────────────────────────

        private sealed class BuiltInRules
        {
            public string Json = "";
            public string? LoadError;
            public RuleCatalog Catalog = new RuleCatalog();
            public Dictionary<string, DiagnosticDescriptor> Descriptors = new Dictionary<string, DiagnosticDescriptor>(StringComparer.Ordinal);

            public static BuiltInRules Load()
            {
                var result = new BuiltInRules();
                try
                {
                    using (var stream = typeof(LeapAnalyzer).Assembly.GetManifestResourceStream(BuiltInResource))
                    {
                        if (stream == null) { result.LoadError = "missing from the Leap package; reinstall Leap"; return result; }
                        using (var reader = new StreamReader(stream)) result.Json = reader.ReadToEnd();
                    }
                    result.Catalog.AddFromJson(result.Json, "built-in leap.rules.json");
                    foreach (var group in result.Catalog.Rules.GroupBy(r => r.Id, StringComparer.Ordinal))
                    {
                        var first = group.First();
                        result.Descriptors[group.Key] = new DiagnosticDescriptor(
                            group.Key, Title(first), "{0}", CategoryOf(group.Key), DiagnosticSeverity.Warning, isEnabledByDefault: true,
                            description: first.FullMessage, helpLinkUri: LeapLinks.RulePage(group.Key));
                    }
                }
                catch (Exception ex)
                {
                    result.LoadError = ex.GetType().Name + ": " + ex.Message;
                }
                return result;
            }

            private static string Title(Rule rule)
            {
                var m = rule.Message;
                int dot = m.IndexOf(". ", StringComparison.Ordinal);
                var title = dot > 0 ? m.Substring(0, dot) : m.TrimEnd('.');
                return title.Length <= 90 ? title : title.Substring(0, 87) + "…";
            }

            /// <summary>Rule id ranges (README): 3xx C#, 4xx packages, 5xx web, 6xx security, 7xx SQL Server.</summary>
            private static string CategoryOf(string id)
            {
                if (id.Length < 5 || !id.StartsWith("LEAP", StringComparison.Ordinal)) return Category;
                switch (id[4])
                {
                    case '3': return Category + ".CSharp";
                    case '4': return Category + ".Packages";
                    case '5': return Category + ".Web";
                    case '6': return Category + ".Security";
                    case '7': return Category + ".Sql";
                    default: return Category;
                }
            }
        }
    }
}
