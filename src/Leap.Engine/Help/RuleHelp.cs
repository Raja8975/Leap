using System.Text;
using Leap.Core;

namespace Leap.Engine.Help;

/// <summary>
/// Plain-language help for every rule, from the same catalog the scanner uses: `leap explain LEAP301` in the
/// terminal (offline) and one Markdown page per rule (`leap docs`, published under docs/rules).
/// A user never needs to know what a code means: the help says what happened, why it matters and what to do.
/// </summary>
public static class RuleHelp
{
    /// <summary>Terminal text for one rule id, or null when the id is unknown.</summary>
    public static string? Explain(RuleCatalog catalog, string ruleId)
    {
        var rules = catalog.Rules.Where(r => r.Id.Equals(ruleId, StringComparison.OrdinalIgnoreCase)).ToList();
        if (rules.Count == 0) return null;

        var first = rules[0];
        var sb = new StringBuilder();
        sb.AppendLine($"{first.Id} · {Title(first)}");
        sb.AppendLine();
        sb.AppendLine("What happened");
        foreach (var r in rules) sb.AppendLine($"  {Line(r)}");
        sb.AppendLine();
        sb.AppendLine("Do this instead");
        foreach (var fix in rules.Select(r => r.Fix).Where(f => !string.IsNullOrEmpty(f)).Distinct()) sb.AppendLine($"  {fix}");
        if (rules.All(r => string.IsNullOrEmpty(r.Fix))) sb.AppendLine("  See the guide below.");
        if (first.Before != null || first.After != null)
        {
            sb.AppendLine();
            if (first.Before != null) sb.AppendLine("Before").AppendLine(Indent(first.Before));
            if (first.After != null) sb.AppendLine("After").AppendLine(Indent(first.After));
        }
        sb.AppendLine();
        sb.AppendLine($"How urgent: {first.SafetyLabel}");
        sb.AppendLine($"  {Safety.Explain(first.Safety)}");
        sb.AppendLine();
        foreach (var docs in rules.Select(r => r.Docs).Where(d => d != null).Distinct()) sb.AppendLine($"Guide: {docs}");
        sb.AppendLine($"Switch it off or change its level: \"severity\": {{ \"{first.Id}\": \"none\" }} in leap.json");
        return sb.ToString().TrimEnd();
    }

    /// <summary>One Markdown help page for a rule id (all catalog entries with that id).</summary>
    public static string Page(IReadOnlyList<Rule> rules)
    {
        var first = rules[0];
        var sb = new StringBuilder();
        sb.AppendLine($"# {first.Id}: {Title(first)}").AppendLine();
        sb.AppendLine($"**How urgent:** {first.SafetyLabel}. {Safety.Explain(first.Safety)}").AppendLine();
        sb.AppendLine("## What happened").AppendLine();
        foreach (var r in rules) sb.AppendLine($"- {Line(r)}");
        sb.AppendLine().AppendLine("## Do this instead").AppendLine();
        var fixes = rules.Select(r => r.Fix).Where(f => !string.IsNullOrEmpty(f)).Distinct().ToList();
        if (fixes.Count == 0) sb.AppendLine("- Follow the guide linked below.");
        foreach (var fix in fixes) sb.AppendLine($"- `{fix}`");
        if (first.Before != null || first.After != null)
        {
            sb.AppendLine().AppendLine("## Example").AppendLine();
            if (first.Before != null) sb.AppendLine("Before:").AppendLine().AppendLine("```").AppendLine(first.Before).AppendLine("```").AppendLine();
            if (first.After != null) sb.AppendLine("After:").AppendLine().AppendLine("```").AppendLine(first.After).AppendLine("```");
        }
        sb.AppendLine().AppendLine("## Where Leap looks").AppendLine();
        sb.AppendLine($"- {Where(first)}");
        var guides = rules.Select(r => r.Docs).Where(d => d != null).Distinct().ToList();
        if (guides.Count > 0)
        {
            sb.AppendLine().AppendLine("## Official guide").AppendLine();
            foreach (var g in guides) sb.AppendLine($"- <{g}>");
        }
        sb.AppendLine().AppendLine("## Change or switch off this rule").AppendLine();
        sb.AppendLine($"In `leap.json`: `\"severity\": {{ \"{first.Id}\": \"none\" }}` (or `info`, `warning`, `error`). " +
                      $"In `.editorconfig`: `dotnet_diagnostic.{first.Id}.severity = none`.");
        return sb.ToString();
    }

    /// <summary>Writes one page per rule id plus an index (README.md). Returns the number of pages.</summary>
    public static int WriteAll(RuleCatalog catalog, string directory, Abstractions.IFileSystem files)
    {
        Directory.CreateDirectory(directory);
        var groups = catalog.Rules.GroupBy(r => r.Id, StringComparer.OrdinalIgnoreCase).OrderBy(g => g.Key).ToList();
        var index = new StringBuilder("# Leap rules\n\nEvery rule in plain words. Click a code for what happened, what to do and how urgent it is.\n\n| Code | What it is about | How urgent |\n| --- | --- | --- |\n");
        foreach (var g in groups)
        {
            var list = g.ToList();
            files.WriteAllText(Path.Combine(directory, g.Key + ".md"), Page(list));
            index.AppendLine($"| [{g.Key}]({g.Key}.md) | {Title(list[0])} | {list[0].SafetyLabel} |");
        }
        files.WriteAllText(Path.Combine(directory, "README.md"), index.ToString());
        return groups.Count;
    }

    /// <summary>The first sentence of the message: a short, human title.</summary>
    public static string Title(Rule rule)
    {
        var m = rule.Message;
        int dot = m.IndexOf(". ", StringComparison.Ordinal);
        return (dot > 0 ? m[..dot] : m).TrimEnd('.');
    }

    private static string Line(Rule r) => r.Kind switch
    {
        RuleKinds.PackageReplaced or RuleKinds.PackageVersion => $"{r.Message} (package: {r.Package}, {r.Ecosystem}{(r.BelowVersion != null ? $", below {r.BelowVersion}" : "")})",
        RuleKinds.ScriptLibrary => $"{r.Message} (script: {r.Library} below {r.BelowVersion})",
        _ => r.Message,
    };

    private static string Where(Rule r) => r.Kind switch
    {
        RuleKinds.PackageReplaced or RuleKinds.PackageVersion => r.Ecosystem == Ecosystems.Npm ? "package.json and package-lock.json" : "NuGet references (.csproj, Directory.Packages.props, packages.config)",
        RuleKinds.MemberReplaced or RuleKinds.NamespaceMoved => "C# code, including Razor views and Blazor components",
        RuleKinds.ScriptLibrary => "<script> and <link> tags in HTML, Razor and Web Forms pages",
        RuleKinds.HtmlElement => "HTML elements in .html, .cshtml, .razor, .aspx and Angular templates",
        _ => r.Languages.Count > 0 ? "Files of type: " + string.Join(", ", r.Languages) : "Web, SQL and C# files",
    };

    private static string Indent(string text) => string.Join(Environment.NewLine, text.Split('\n').Select(l => "  " + l.TrimEnd('\r')));
}
