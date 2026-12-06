using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Leap.Core
{
    /// <summary>
    /// Which language a file is, by name, and how to blank out its comments so rules never fire on commented-out code.
    /// One list for the whole Microsoft web stack: ASP.NET (Razor, Blazor, Web Forms), HTML, CSS, JavaScript/TypeScript
    /// (Angular, AngularJS, React, jQuery), SQL Server scripts and C#.
    /// </summary>
    public static class FileLanguages
    {
        public const string Html = "html";         // .html .htm (also Angular component templates)
        public const string Razor = "razor";       // .cshtml (MVC / Razor Pages), .razor (Blazor)
        public const string WebForms = "webforms"; // .aspx .ascx .master (ASP.NET Web Forms)
        public const string Css = "css";           // .css .scss .sass .less
        public const string Script = "script";     // .js .jsx .ts .tsx .mjs .cjs
        public const string Sql = "sql";           // .sql (SQL Server / T-SQL)
        public const string CSharp = "csharp";     // .cs

        public static readonly IList<string> All = new[] { Html, Razor, WebForms, Css, Script, Sql, CSharp };

        /// <summary>Languages that contain HTML elements.</summary>
        public static readonly IList<string> MarkupLanguages = new[] { Html, Razor, WebForms };

        /// <summary>Files Leap reads for text rules. package.json is read separately (packages).</summary>
        public static readonly IList<string> Extensions = new[]
        {
            ".html", ".htm", ".cshtml", ".razor", ".aspx", ".ascx", ".master",
            ".css", ".scss", ".sass", ".less", ".js", ".jsx", ".ts", ".tsx", ".mjs", ".cjs", ".sql",
        };

        /// <summary>The language of a file, or null when Leap does not read it.</summary>
        public static string? Of(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            var name = Path.GetFileName(path).ToLowerInvariant();
            if (name.EndsWith(".d.ts", StringComparison.Ordinal)) return null;      // type declarations, not code
            if (name.Contains(".min.")) return null;                                   // minified vendor files
            switch (Path.GetExtension(name))
            {
                case ".html": case ".htm": return Html;
                case ".cshtml": case ".razor": return Razor;
                case ".aspx": case ".ascx": case ".master": return WebForms;
                case ".css": case ".scss": case ".sass": case ".less": return Css;
                case ".js": case ".jsx": case ".ts": case ".tsx": case ".mjs": case ".cjs": return Script;
                case ".sql": return Sql;
                case ".cs": return CSharp;
                default: return null;
            }
        }

        /// <summary>
        /// Same text, same length, same line breaks, but comments replaced by spaces.
        /// Positions found in the masked text are therefore exact positions in the original file.
        /// </summary>
        public static string MaskComments(string text, string language)
        {
            if (string.IsNullOrEmpty(text)) return text;
            var sb = new StringBuilder(text);
            switch (language)
            {
                case Html:
                    Blank(sb, text, "<!--", "-->");
                    break;
                case Razor:
                    Blank(sb, text, "<!--", "-->");
                    Blank(sb, text, "@*", "*@");
                    break;
                case WebForms:
                    Blank(sb, text, "<%--", "--%>");
                    Blank(sb, text, "<!--", "-->");
                    break;
                case Css:
                    Blank(sb, text, "/*", "*/");
                    break;
                case Script:
                case CSharp:
                    BlankCStyle(sb, text);
                    break;
                case Sql:
                    Blank(sb, text, "/*", "*/");
                    BlankLine(sb, text, "--");
                    break;
            }
            return sb.ToString();
        }

        private static void Blank(StringBuilder sb, string text, string open, string close)
        {
            int i = 0;
            while ((i = text.IndexOf(open, i, StringComparison.Ordinal)) >= 0)
            {
                int end = text.IndexOf(close, i + open.Length, StringComparison.Ordinal);
                int stop = end < 0 ? text.Length : end + close.Length;
                for (int k = i; k < stop; k++) if (text[k] != '\n' && text[k] != '\r') sb[k] = ' ';
                i = stop;
            }
        }

        private static void BlankLine(StringBuilder sb, string text, string marker)
        {
            int i = 0;
            while ((i = text.IndexOf(marker, i, StringComparison.Ordinal)) >= 0)
            {
                if (sb[i] == ' ') { i += marker.Length; continue; } // already inside a block comment
                int end = text.IndexOf('\n', i);
                int stop = end < 0 ? text.Length : end;
                for (int k = i; k < stop; k++) if (text[k] != '\r') sb[k] = ' ';
                i = stop;
            }
        }

        /// <summary>// and /* */ comments, skipping string literals so "http://x" is not treated as a comment.</summary>
        private static void BlankCStyle(StringBuilder sb, string text)
        {
            int i = 0;
            while (i < text.Length)
            {
                char c = text[i];
                if (c == '"' || c == '\'' || c == '`')
                {
                    int j = i + 1;
                    while (j < text.Length && text[j] != c && text[j] != '\n') { if (text[j] == '\\') j++; j++; }
                    i = j + 1;
                }
                else if (c == '/' && i + 1 < text.Length && text[i + 1] == '/')
                {
                    while (i < text.Length && text[i] != '\n') { if (text[i] != '\r') sb[i] = ' '; i++; }
                }
                else if (c == '/' && i + 1 < text.Length && text[i + 1] == '*')
                {
                    int end = text.IndexOf("*/", i + 2, StringComparison.Ordinal);
                    int stop = end < 0 ? text.Length : end + 2;
                    for (int k = i; k < stop; k++) if (text[k] != '\n' && text[k] != '\r') sb[k] = ' ';
                    i = stop;
                }
                else i++;
            }
        }
    }

    /// <summary>
    /// Tolerant version for packages and script URLs: "^3.4.1", "~1.12", "v2.0.0-beta.1", ">=4.17.0" → 3.4.1, 1.12.0, 2.0.0, 4.17.0.
    /// Pre-release labels are ignored. Anything without leading digits ("latest", "*", git URLs) is not a version.
    /// </summary>
    public readonly struct LooseVersion : IComparable<LooseVersion>
    {
        private LooseVersion(int major, int minor, int patch, int revision)
        {
            Major = major; Minor = minor; Patch = patch; Revision = revision;
        }

        public int Major { get; }
        public int Minor { get; }
        public int Patch { get; }
        public int Revision { get; }

        public static bool TryParse(string? text, out LooseVersion version)
        {
            version = default;
            if (string.IsNullOrWhiteSpace(text)) return false;
            var s = text!.Trim();
            int i = 0;
            while (i < s.Length && (s[i] == '^' || s[i] == '~' || s[i] == '>' || s[i] == '=' || s[i] == 'v' || s[i] == 'V' || s[i] == ' ' || s[i] == '[' || s[i] == '(')) i++;
            int start = i;
            while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.')) i++;
            if (i == start) return false;

            var parts = s.Substring(start, i - start).Trim('.').Split('.');
            var n = new int[4];
            for (int k = 0; k < parts.Length && k < 4; k++)
                if (!int.TryParse(parts[k], NumberStyles.None, CultureInfo.InvariantCulture, out n[k])) return false;
            version = new LooseVersion(n[0], n[1], n[2], n[3]);
            return true;
        }

        public int CompareTo(LooseVersion o)
        {
            if (Major != o.Major) return Major.CompareTo(o.Major);
            if (Minor != o.Minor) return Minor.CompareTo(o.Minor);
            if (Patch != o.Patch) return Patch.CompareTo(o.Patch);
            return Revision.CompareTo(o.Revision);
        }

        public override string ToString() =>
            Major + "." + Minor + "." + Patch + (Revision > 0 ? "." + Revision : "");
    }
}
