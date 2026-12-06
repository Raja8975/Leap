using Leap.Core;
using Leap.Engine.Abstractions;
using Leap.Engine.Diagnostics;

namespace Leap.Engine.Reporting;

/// <summary>Everything a report writer needs, in one object, so writers depend on nothing else.</summary>
public sealed class ReportContext
{
    public ReportContext(IReadOnlyList<Finding> findings, string root, DateTimeOffset generatedAt,
        IReadOnlyList<ScanIssue>? issues = null, IReadOnlyList<string>? warnings = null,
        string? timestampFormat = null, bool utc = false)
    {
        Findings = findings;
        Root = root;
        GeneratedAt = generatedAt;
        Issues = issues ?? [];
        Warnings = warnings ?? [];
        TimestampFormat = string.IsNullOrWhiteSpace(timestampFormat) ? LeapTime.DefaultFormat : timestampFormat!;
        Utc = utc;
    }

    public IReadOnlyList<Finding> Findings { get; }
    public string Root { get; }
    public DateTimeOffset GeneratedAt { get; }
    public IReadOnlyList<ScanIssue> Issues { get; }
    public IReadOnlyList<string> Warnings { get; }
    public string TimestampFormat { get; }
    public bool Utc { get; }

    /// <summary>The marker that starts each finding, so Leap's lines stand out from other tools' output.</summary>
    public string Marker => "\u25B6 Leap";

    // ── Optional: blue "▶ Leap" in a colour terminal (disabled; kept for later) ────────────────────────────────
    // To enable: uncomment these lines, delete the plain Marker above, add "bool useColor = false" to the
    // constructor (UseColor = useColor;), and uncomment the matching lines in Leap.Cli/Program.cs and
    // PlainLanguageTests.cs. Only the marker is coloured; the message after it keeps the normal colour.
    //
    // /// <summary>Colour the "▶ Leap" marker (terminal only; never in files, pipes or with NO_COLOR set).</summary>
    // public bool UseColor { get; }
    //
    // /// <summary>"▶ Leap" in bright blue on a colour terminal, plain everywhere else.</summary>
    // public string Marker => UseColor ? "\u001b[94m\u25B6 Leap\u001b[0m" : "\u25B6 Leap";

    /// <summary>A time in the team's format (default DD-MM-YYYY HH:mm:ss).</summary>
    public string Time(DateTimeOffset t) => LeapTime.Format(t, TimestampFormat, Utc);

    public string Relative(string path)
    {
        try { return Path.GetRelativePath(Root, path).Replace('\\', '/'); }
        catch (ArgumentException) { return path; }
    }
}

/// <summary>All report writers by format name. Adding a format = registering a writer; nothing else changes.</summary>
public sealed class ReportWriterRegistry
{
    private readonly Dictionary<string, IReportWriter> _writers = new(StringComparer.OrdinalIgnoreCase);

    public IEnumerable<string> Formats => _writers.Keys.OrderBy(k => k);

    public ReportWriterRegistry Register(IReportWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        _writers[writer.Format] = writer;
        return this;
    }

    public bool TryGet(string format, out IReportWriter writer) => _writers.TryGetValue(format, out writer!);

    public static ReportWriterRegistry CreateDefault() =>
        new ReportWriterRegistry()
            .Register(new TextReportWriter())
            .Register(new JsonReportWriter())
            .Register(new SarifReportWriter());
}
