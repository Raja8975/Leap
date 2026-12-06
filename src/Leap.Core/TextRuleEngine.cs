using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Leap.Core
{
    /// <summary>One rule hit in a text file. Start/Length are positions in the original text; Line/Column are 1-based.</summary>
    public sealed class TextMatch
    {
        public TextMatch(Rule rule, int start, int length, int line, int column, string? detail)
        {
            Rule = rule; Start = start; Length = length; Line = line; Column = column; Detail = detail;
        }

        public Rule Rule { get; }
        public int Start { get; }
        public int Length { get; }
        public int Line { get; }
        public int Column { get; }

        /// <summary>Extra context, e.g. the version found ("jquery 1.12.4").</summary>
        public string? Detail { get; }
    }

    /// <summary>An HTML start tag found by <see cref="TextRuleEngine.Tags"/>.</summary>
    public sealed class MarkupTag
    {
        public MarkupTag(string name, int start, int length, Dictionary<string, MarkupAttribute> attributes)
        {
            Name = name; Start = start; Length = length; Attributes = attributes;
        }

        public string Name { get; }
        public int Start { get; }
        public int Length { get; }
        public Dictionary<string, MarkupAttribute> Attributes { get; }
    }

    public sealed class MarkupAttribute
    {
        public MarkupAttribute(string name, string value, int start)
        {
            Name = name; Value = value; Start = start;
        }

        public string Name { get; }
        public string Value { get; }
        public int Start { get; }
    }

    /// <summary>
    /// Runs html-element, text-pattern and script-library rules over one file. Shared by the command line and the
    /// Visual Studio analyzer, so both always report the same thing. No dependencies, never throws for bad input:
    /// a rule that fails on a file (e.g. a regex timeout) is reported through <c>onRuleError</c> and the others still run.
    /// </summary>
    public static class TextRuleEngine
    {
        private static readonly Regex RazorUsing = new Regex(@"^[ \t]*@using[ \t]+(?<ns>[A-Za-z_][\w.]*)[ \t]*;?[ \t]*\r?$",
            RegexOptions.Multiline | RegexOptions.CultureInvariant, Rule.RegexTimeout);

        /// <param name="path">File path (used for the language and the rule "files" filter).</param>
        /// <param name="text">File content.</param>
        /// <param name="rules">All rules; each is filtered by kind and language here.</param>
        /// <param name="includeRazorUsings">Also check Razor "@using X" against namespace-moved rules (the CLI; the IDE sees them as C#).</param>
        /// <param name="onRuleError">Called when one rule cannot be applied to this file; the rest continue.</param>
        public static List<TextMatch> Scan(string path, string text, IEnumerable<Rule> rules, bool includeRazorUsings = false,
            Action<Rule, Exception>? onRuleError = null)
        {
            var result = new List<TextMatch>();
            var language = FileLanguages.Of(path);
            if (language == null || string.IsNullOrEmpty(text)) return result;

            var masked = FileLanguages.MaskComments(text, language);
            var lines = LineStarts(text);
            var applicable = rules.Where(r => (r.IsTextRule && r.AppliesTo(language, path))
                                              || (includeRazorUsings && language == FileLanguages.Razor && r.Kind == RuleKinds.NamespaceMoved)).ToList();
            if (applicable.Count == 0) return result;

            List<MarkupTag>? tags = null;
            if (applicable.Any(r => r.Kind == RuleKinds.HtmlElement || r.Kind == RuleKinds.ScriptLibrary))
                tags = Tags(masked, language);

            foreach (var rule in applicable)
            {
                try
                {
                    switch (rule.Kind)
                    {
                        case RuleKinds.HtmlElement: Elements(rule, tags!, lines, result); break;
                        case RuleKinds.TextPattern: Patterns(rule, masked, lines, result); break;
                        case RuleKinds.ScriptLibrary: Libraries(rule, tags!, lines, result); break;
                        case RuleKinds.NamespaceMoved: Usings(rule, masked, lines, result); break;
                    }
                }
                catch (Exception ex) when (!(ex is OperationCanceledException))
                {
                    onRuleError?.Invoke(rule, ex);
                }
            }
            return result.OrderBy(m => m.Start).ToList();
        }

        private static void Elements(Rule rule, List<MarkupTag> tags, int[] lines, List<TextMatch> result)
        {
            foreach (var tag in tags)
            {
                if (rule.ElementNames != null && !rule.ElementNames.Contains(tag.Name)) continue;

                bool ok = true;
                MarkupAttribute? hit = null;
                foreach (var cond in rule.CompiledWhen)
                {
                    if (!tag.Attributes.TryGetValue(cond.Key, out var attr) || !cond.Value.IsMatch(attr.Value)) { ok = false; break; }
                    hit ??= attr;
                }
                if (!ok) continue;
                if (rule.Missing != null && tag.Attributes.ContainsKey(rule.Missing)) continue;

                int start = hit?.Start ?? tag.Start;
                int length = hit != null ? hit.Name.Length : tag.Name.Length + 1;
                result.Add(Match(rule, start, length, lines, null));
            }
        }

        private static void Patterns(Rule rule, string masked, int[] lines, List<TextMatch> result)
        {
            foreach (Match m in rule.CompiledPattern!.Matches(masked))
                result.Add(Match(rule, m.Index, Math.Max(1, m.Length), lines, null));
        }

        private static void Libraries(Rule rule, List<MarkupTag> tags, int[] lines, List<TextMatch> result)
        {
            foreach (var tag in tags)
            {
                string attrName = tag.Name.Equals("script", StringComparison.OrdinalIgnoreCase) ? "src"
                    : tag.Name.Equals("link", StringComparison.OrdinalIgnoreCase) ? "href" : "";
                if (attrName.Length == 0 || !tag.Attributes.TryGetValue(attrName, out var attr)) continue;

                var m = rule.CompiledLibrary!.Match(attr.Value);
                if (!m.Success) continue;
                var version = m.Groups["v"].Value;
                if (!rule.AppliesToVersion(version)) continue;
                result.Add(Match(rule, attr.Start, attr.Name.Length, lines, rule.Library + " " + version));
            }
        }

        private static void Usings(Rule rule, string masked, int[] lines, List<TextMatch> result)
        {
            foreach (Match m in RazorUsing.Matches(masked))
            {
                var ns = m.Groups["ns"];
                if (string.Equals(ns.Value, rule.From, StringComparison.Ordinal))
                    result.Add(Match(rule, ns.Index, ns.Length, lines, null));
            }
        }

        /// <summary>
        /// Start tags in HTML-like text, tolerant of Razor, Blazor, Web Forms and Angular syntax.
        /// Skips the contents of script/style (raw text), Razor/Web Forms code markers, and PascalCase
        /// Blazor components in .razor files (&lt;MyGrid&gt; is a component, not HTML).
        /// </summary>
        public static List<MarkupTag> Tags(string text, string language)
        {
            var tags = new List<MarkupTag>();
            int i = 0;
            while (i < text.Length)
            {
                int lt = text.IndexOf('<', i);
                if (lt < 0 || lt + 1 >= text.Length) break;
                char first = text[lt + 1];
                if (!char.IsLetter(first)) { i = lt + 1; continue; }

                int p = lt + 1;
                while (p < text.Length && (char.IsLetterOrDigit(text[p]) || text[p] == '-' || text[p] == ':' || text[p] == '.')) p++;
                var name = text.Substring(lt + 1, p - lt - 1);

                var attrs = new Dictionary<string, MarkupAttribute>(StringComparer.OrdinalIgnoreCase);
                int end = ReadAttributes(text, p, attrs);
                bool component = language == FileLanguages.Razor && char.IsUpper(first);
                if (!component && !name.Contains(":"))
                    tags.Add(new MarkupTag(name.ToLowerInvariant(), lt, end - lt, attrs));

                i = end;
                bool selfClosing = end >= 2 && text[end - 2] == '/';
                if (!selfClosing && (name.Equals("script", StringComparison.OrdinalIgnoreCase) || name.Equals("style", StringComparison.OrdinalIgnoreCase)))
                {
                    int close = text.IndexOf("</" + name, i, StringComparison.OrdinalIgnoreCase);
                    i = close < 0 ? text.Length : close;
                }
            }
            return tags;
        }

        /// <summary>Reads attributes until the closing '&gt;' (quotes respected). Returns the index after '&gt;'.</summary>
        private static int ReadAttributes(string text, int p, Dictionary<string, MarkupAttribute> attrs)
        {
            while (p < text.Length)
            {
                while (p < text.Length && char.IsWhiteSpace(text[p])) p++;
                if (p >= text.Length) return p;
                if (text[p] == '>') return p + 1;
                if (text[p] == '/' && p + 1 < text.Length && text[p + 1] == '>') return p + 2;

                int nameStart = p;
                while (p < text.Length && !char.IsWhiteSpace(text[p]) && text[p] != '=' && text[p] != '>' && !(text[p] == '/' && p + 1 < text.Length && text[p + 1] == '>'))
                {
                    if (text[p] == '"' || text[p] == '\'') { p = SkipQuoted(text, p); continue; } // e.g. Razor @(x ? "a" : "b")
                    p++;
                }
                if (p == nameStart) { p++; continue; }
                var name = text.Substring(nameStart, p - nameStart);

                while (p < text.Length && char.IsWhiteSpace(text[p])) p++;
                string value = "";
                if (p < text.Length && text[p] == '=')
                {
                    p++;
                    while (p < text.Length && char.IsWhiteSpace(text[p])) p++;
                    if (p < text.Length && (text[p] == '"' || text[p] == '\''))
                    {
                        int close = SkipQuoted(text, p);
                        value = text.Substring(p + 1, Math.Max(0, close - p - 2));
                        p = close;
                    }
                    else
                    {
                        int vs = p;
                        while (p < text.Length && !char.IsWhiteSpace(text[p]) && text[p] != '>') p++;
                        value = text.Substring(vs, p - vs);
                    }
                }
                if (!attrs.ContainsKey(name)) attrs[name] = new MarkupAttribute(name, value, nameStart);
            }
            return p;
        }

        private static int SkipQuoted(string text, int p)
        {
            char q = text[p];
            int close = text.IndexOf(q, p + 1);
            return close < 0 ? text.Length : close + 1;
        }

        private static TextMatch Match(Rule rule, int start, int length, int[] lines, string? detail)
        {
            int line = Array.BinarySearch(lines, start);
            if (line < 0) line = ~line - 1;
            return new TextMatch(rule, start, length, line + 1, start - lines[line] + 1, detail);
        }

        private static int[] LineStarts(string text)
        {
            var starts = new List<int> { 0 };
            for (int i = 0; i < text.Length; i++) if (text[i] == '\n') starts.Add(i + 1);
            return starts.ToArray();
        }
    }
}
