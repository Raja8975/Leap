using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace Leap.Core
{
    /// <summary>One stack frame, split into the parts support needs: class, method, line (and file).</summary>
    public sealed class StackFrameInfo
    {
        public StackFrameInfo(string @class, string method, int line, int column, string? file)
        {
            Class = @class;
            Method = method;
            Line = line;
            Column = column;
            File = file;
        }

        /// <summary>Full class name, e.g. "Leap.Engine.Checks.CSharpSourceCheck" (compiler-generated names cleaned up).</summary>
        public string Class { get; }

        /// <summary>Method name, e.g. "Run", "ScanAsync", "Fail (local function in Main)".</summary>
        public string Method { get; }

        /// <summary>Source line, or 0 when symbols are not available.</summary>
        public int Line { get; }

        public int Column { get; }

        /// <summary>Leap source file name only (never a full build-machine path).</summary>
        public string? File { get; }

        public bool HasLine => Line > 0;
        public string LineText => HasLine ? Line.ToString(CultureInfo.InvariantCulture) : "?";

        /// <summary>True for Leap's own code, which is what a bug report needs first.</summary>
        public bool IsLeapCode => Class.StartsWith("Leap.", StringComparison.Ordinal);

        public override string ToString() =>
            "class " + Class + " | method " + Method + " | line " + LineText + (File != null ? " | file " + File : "");
    }

    /// <summary>
    /// Everything about an exception, broken down for analysis: type, message, HResult, the frame that threw,
    /// the first frame in Leap's own code, every frame (class / method / line separately), inner exceptions and the raw text.
    /// Never throws, whatever the exception looks like.
    /// </summary>
    public sealed class ExceptionDetails
    {
        private const int MaxInnerDepth = 5;

        private static readonly Regex FrameText = new Regex(
            @"^\s*at (?<member>[^(]+)\((?<args>[^)]*)\)(?: in (?<file>.+):line (?<line>\d+))?",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private ExceptionDetails(string type, string message, int hResult, IReadOnlyList<StackFrameInfo> frames,
            IReadOnlyList<ExceptionDetails> inner, string raw)
        {
            Type = type;
            Message = message;
            HResult = hResult;
            Frames = frames;
            Inner = inner;
            Raw = raw;
        }

        public string Type { get; }
        public string Message { get; }
        public int HResult { get; }

        /// <summary>Most recent call first: Frames[0] is where the exception was thrown.</summary>
        public IReadOnlyList<StackFrameInfo> Frames { get; }

        public IReadOnlyList<ExceptionDetails> Inner { get; }

        /// <summary>exception.ToString(): the complete .NET text, kept as a last resort for the log.</summary>
        public string Raw { get; }

        /// <summary>Where it was thrown (may be inside .NET itself, e.g. FileStream).</summary>
        public StackFrameInfo? ThrownAt => Frames.Count > 0 ? Frames[0] : null;

        /// <summary>The first frame in Leap's own code: the class, method and line to open first.</summary>
        public StackFrameInfo? LeapOrigin => Frames.FirstOrDefault(f => f.IsLeapCode) ?? ThrownAt;

        /// <summary>The innermost exception: usually the real cause.</summary>
        public ExceptionDetails RootCause => Inner.Count == 0 ? this : Inner[0].RootCause;

        public static ExceptionDetails From(Exception exception) => From(exception, 0);

        private static ExceptionDetails From(Exception ex, int depth)
        {
            string raw;
            try { raw = ex.ToString(); }
            catch (Exception) { raw = ex.GetType().FullName + ": " + SafeMessage(ex); }

            var frames = ReadFrames(ex);

            var inner = new List<ExceptionDetails>();
            if (depth < MaxInnerDepth)
            {
                if (ex is AggregateException aggregate)
                    inner.AddRange(aggregate.InnerExceptions.Take(10).Select(e => From(e, depth + 1)));
                else if (ex.InnerException != null)
                    inner.Add(From(ex.InnerException, depth + 1));
            }

            return new ExceptionDetails(ex.GetType().FullName ?? ex.GetType().Name, SafeMessage(ex), ex.HResult, frames, inner, raw);
        }

        /// <summary>Readable multi-line block: summary first, then every frame as columns, then inner exceptions.</summary>
        public string Format(string indent = "")
        {
            var sb = new StringBuilder();
            Append(sb, indent, this, "");
            return sb.ToString().TrimEnd();
        }

        private static void Append(StringBuilder sb, string indent, ExceptionDetails d, string title)
        {
            if (title.Length > 0) sb.Append(indent).AppendLine(title);
            sb.Append(indent).Append("Exception  : ").Append(d.Type)
              .Append(" (HResult 0x").Append(d.HResult.ToString("X8", CultureInfo.InvariantCulture)).AppendLine(")");
            sb.Append(indent).Append("Message    : ").AppendLine(d.Message);

            var origin = d.LeapOrigin;
            if (origin == null)
            {
                sb.Append(indent).AppendLine("Location   : not available (the exception was created but never thrown)");
            }
            else
            {
                sb.Append(indent).Append("Class      : ").AppendLine(origin.Class);
                sb.Append(indent).Append("Method     : ").AppendLine(origin.Method);
                sb.Append(indent).Append("Line       : ").Append(origin.LineText)
                  .AppendLine(origin.HasLine ? (origin.File != null ? "  (" + origin.File + ")" : "") : "  (symbols not available)");
                var thrown = d.ThrownAt;
                if (thrown != null && !ReferenceEquals(thrown, origin))
                    sb.Append(indent).Append("Thrown in  : ").AppendLine(thrown.ToString());
            }

            if (d.Frames.Count > 0)
            {
                sb.Append(indent).AppendLine("Stack trace (most recent call first):");
                int classWidth = Math.Min(70, d.Frames.Max(f => f.Class.Length));
                int methodWidth = Math.Min(45, d.Frames.Max(f => f.Method.Length));
                sb.Append(indent).Append("  #   ").Append("Class".PadRight(classWidth)).Append("  ")
                  .Append("Method".PadRight(methodWidth)).AppendLine("  Line   File");
                for (int i = 0; i < d.Frames.Count; i++)
                {
                    var f = d.Frames[i];
                    sb.Append(indent).Append("  ").Append(i.ToString(CultureInfo.InvariantCulture).PadRight(3)).Append(' ')
                      .Append(Fit(f.Class, classWidth)).Append("  ")
                      .Append(Fit(f.Method, methodWidth)).Append("  ")
                      .Append(f.LineText.PadRight(6)).Append(' ')
                      .AppendLine(f.File ?? "");
                }
            }

            for (int i = 0; i < d.Inner.Count; i++)
                Append(sb, indent + "  ", d.Inner[i], "Inner exception " + (i + 1) + " of " + d.Inner.Count + ":");
        }

        private static IReadOnlyList<StackFrameInfo> ReadFrames(Exception ex)
        {
            var result = new List<StackFrameInfo>();
            try
            {
                var frames = new StackTrace(ex, fNeedFileInfo: true).GetFrames();
                if (frames != null)
                {
                    foreach (var frame in frames)
                    {
                        var method = frame?.GetMethod();
                        if (method == null) continue;
                        Describe(method, out var cls, out var name);
                        if (IsNoise(cls)) continue;
                        result.Add(new StackFrameInfo(cls, name, frame!.GetFileLineNumber(), frame.GetFileColumnNumber(), FileName(frame.GetFileName())));
                    }
                }
            }
            catch (Exception)
            {
                result.Clear(); // fall back to the text below
            }

            if (result.Count == 0 && !string.IsNullOrEmpty(ex.StackTrace))
                result.AddRange(ParseText(ex.StackTrace!));
            return result;
        }

        /// <summary>Fallback when reflection data is missing (trimmed or AOT builds): parse "at A.B.C(...) in X.cs:line 12".</summary>
        private static List<StackFrameInfo> ParseText(string stackTrace)
        {
            var result = new List<StackFrameInfo>();
            foreach (var line in stackTrace.Split('\n'))
            {
                var m = FrameText.Match(line);
                if (!m.Success) continue;
                var member = m.Groups["member"].Value.Trim();
                int dot = member.LastIndexOf('.');
                var cls = dot > 0 ? member.Substring(0, dot) : "<unknown>";
                var name = dot > 0 ? member.Substring(dot + 1) : member;
                cls = CleanTypeText(cls, ref name);
                int.TryParse(m.Groups["line"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var lineNo);
                result.Add(new StackFrameInfo(cls, CleanMethod(name), lineNo, 0,
                    m.Groups["file"].Success ? FileName(m.Groups["file"].Value) : null));
            }
            return result;
        }

        /// <summary>Turns compiler-generated names (async state machines, lambdas, local functions) back into what the developer wrote.</summary>
        private static void Describe(MethodBase method, out string cls, out string name)
        {
            var type = method.DeclaringType;
            name = method.Name;

            // async / iterator: class "<ScanAsync>d__5", method "MoveNext" → method "ScanAsync" on the outer class
            if (type != null && type.Name.StartsWith("<", StringComparison.Ordinal) && (name == "MoveNext" || name == "SetStateMachine"))
            {
                name = type.Name;
                type = type.DeclaringType;
            }

            name = CleanMethod(name);
            while (type != null && type.Name.StartsWith("<", StringComparison.Ordinal) && type.DeclaringType != null)
                type = type.DeclaringType; // closure classes "<>c", "<>c__DisplayClass3_0"

            cls = type == null ? "<unknown>" : TypeName(type);
        }

        /// <summary>"&lt;Scan&gt;b__3_0" → "Scan (lambda)"; "&lt;&lt;Main&gt;$&gt;g__Fail|0_1" → "Fail (local function in Main)"; "&lt;Main&gt;$" → "Main".</summary>
        private static string CleanMethod(string name)
        {
            if (!name.StartsWith("<", StringComparison.Ordinal)) return name;
            int close = MatchingClose(name);
            if (close < 0) return name;

            var outer = CleanMethod(name.Substring(1, close - 1));
            var rest = name.Substring(close + 1);

            if (rest.StartsWith("g__", StringComparison.Ordinal))
            {
                var local = rest.Substring(3);
                int bar = local.IndexOf('|');
                if (bar >= 0) local = local.Substring(0, bar);
                return local + " (local function in " + outer + ")";
            }
            if (rest.StartsWith("b__", StringComparison.Ordinal)) return outer + " (lambda)";
            return outer; // "<Main>$" (top-level statements), "<ScanAsync>d__5" (state machine)
        }

        private static int MatchingClose(string s)
        {
            int depth = 0;
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '<') depth++;
                else if (s[i] == '>' && --depth == 0) return i;
            }
            return -1;
        }

        private static string CleanTypeText(string cls, ref string method)
        {
            // Text form of a state machine: "Leap.X.<ScanAsync>d__5.MoveNext"
            int gen = cls.IndexOf(".<", StringComparison.Ordinal);
            if (gen < 0) return cls;
            if (method == "MoveNext") method = cls.Substring(gen + 1);
            return cls.Substring(0, gen);
        }

        private static string TypeName(Type type)
        {
            var parts = new List<string>();
            for (var t = type; t != null; t = t.DeclaringType)
            {
                var n = t.Name;
                int tick = n.IndexOf('`');
                parts.Insert(0, tick >= 0 ? n.Substring(0, tick) : n);
            }
            return (string.IsNullOrEmpty(type.Namespace) ? "" : type.Namespace + ".") + string.Join(".", parts);
        }

        /// <summary>Async plumbing frames add length but no information.</summary>
        private static bool IsNoise(string cls) =>
            cls.StartsWith("System.Runtime.CompilerServices.", StringComparison.Ordinal) ||
            cls.StartsWith("System.Runtime.ExceptionServices.", StringComparison.Ordinal);

        private static string? FileName(string? path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            try { return Path.GetFileName(path); }
            catch (ArgumentException) { return null; }
        }

        private static string Fit(string text, int width) =>
            text.Length <= width ? text.PadRight(width) : "…" + text.Substring(text.Length - width + 1);

        private static string SafeMessage(Exception ex)
        {
            try { return ex.Message; }
            catch (Exception) { return "(message not available)"; }
        }
    }
}
