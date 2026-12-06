using System.Runtime.InteropServices;
using System.Text;
using Leap.Core;
using Leap.Engine.Abstractions;

namespace Leap.Engine.Diagnostics;

/// <summary>
/// The local diagnostic log: everything support needs to analyse a reported problem, nothing more.
/// <list type="bullet">
/// <item>Every line has a timestamp (default DD-MM-YYYY HH:mm:ss, 24-hour) and the milliseconds since start.</item>
/// <item>Every error shows exception, message, then <b>class</b>, <b>method</b> and <b>line</b> on separate lines,
/// then the whole stack as columns, inner exceptions, and the raw .NET text.</item>
/// <item>Never contains source code. With --redact-paths, folder names are replaced by &lt;root&gt;, also inside messages.</item>
/// </list>
/// Entries are kept in memory and formatted when written, so the time format from leap.json applies to every line.
/// </summary>
public sealed class DiagnosticLog : ILeapLogger
{
    private readonly record struct Entry(DateTimeOffset Time, long ElapsedMs, string Level, string Text, string? Detail);

    private readonly List<Entry> _entries = new();
    private readonly object _gate = new();
    private readonly IClock _clock;
    private readonly IFileSystem _files;
    private readonly DateTimeOffset _started;
    private readonly string _root;
    private readonly bool _redactPaths;
    private string _timeFormat = LeapTime.DefaultFormat;
    private bool _utc;

    public DiagnosticLog(string root, bool redactPaths, IClock? clock = null, IFileSystem? files = null)
    {
        _root = root;
        _redactPaths = redactPaths;
        _clock = clock ?? SystemClock.Instance;
        _files = files ?? PhysicalFileSystem.Instance;
        _started = _clock.Now;
    }

    /// <summary>Applies the team's time settings (leap.json "log") to the whole log, including lines already recorded.</summary>
    public void UseTimeFormat(string format, bool utc)
    {
        _timeFormat = LeapTime.IsValidFormat(format) ? format : LeapTime.DefaultFormat;
        _utc = utc;
    }

    public string Time(DateTimeOffset t) => LeapTime.Format(t, _timeFormat, _utc);

    public void Info(string message) => Add("INFO ", message, null);

    public void Warn(string message) => Add("WARN ", message, null);

    public void Issue(ScanIssue issue)
    {
        var detail = issue.Error == null
            ? "    Message    : " + issue.Message
            : issue.Error.Format("    ") + Environment.NewLine + Raw(issue.Error);
        Add("ERROR", $"{issue.Code} | {issue.Stage} | {Path_(issue.Path)}", detail, issue.Time);
    }

    public void Fatal(string errorCode, Exception exception)
    {
        var details = ExceptionDetails.From(exception);
        Add("FATAL", $"{errorCode} | {details.Type}: {details.Message}", details.Format("    ") + Environment.NewLine + Raw(details));
    }

    /// <summary>The whole log as text (also used by tests).</summary>
    public string Render()
    {
        var now = _clock.Now;
        var sb = new StringBuilder()
            .AppendLine("==== Leap diagnostic log ====")
            .AppendLine("Attach this file when reporting an issue. It contains no source code.")
            .AppendLine()
            .AppendLine($"Log format       : {LeapVersion.LogFormat}")
            .AppendLine($"Leap version     : {LeapVersion.Product}")
            .AppendLine($"Schemas          : leap.json {LeapVersion.ConfigSchema}, rules {LeapVersion.RulesSchema}, report {LeapVersion.ReportSchema}")
            .AppendLine($".NET runtime     : {RuntimeInformation.FrameworkDescription}")
            .AppendLine($"OS               : {RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture})")
            .AppendLine($"Command line     : leap {string.Join(' ', Environment.GetCommandLineArgs().Skip(1))}")
            .AppendLine($"Scan root        : {Path_(_root)}")
            .AppendLine($"Started          : {Time(_started)} ({(_utc ? "UTC" : "local, UTC" + LeapTime.Offset(_started))})  =  {LeapTime.Format(_started, LeapTime.DefaultFormat, utc: true)} UTC")
            .AppendLine($"Time format      : {_timeFormat} (day-month-year, 24-hour)")
            .AppendLine("Network requests : 0 (Phase 1 is fully offline)")
            .AppendLine();

        Entry[] entries;
        lock (_gate) entries = _entries.ToArray();
        foreach (var e in entries)
        {
            sb.Append(Time(e.Time)).Append(" | +").Append(e.ElapsedMs.ToString().PadLeft(6)).Append(" ms | ")
              .Append(e.Level).Append(" | ").AppendLine(e.Text);
            if (e.Detail != null) sb.AppendLine(Redact(e.Detail)).AppendLine();
        }

        sb.AppendLine().AppendLine($"Finished         : {Time(now)} after {(long)(now - _started).TotalMilliseconds} ms.");
        return sb.ToString();
    }

    public string Write(string file)
    {
        var full = Path.GetFullPath(file);
        _files.WriteAllText(full, Render());
        return full;
    }

    /// <summary>Writes the log to the temp folder when no --log was given, so nothing is lost. Name: leap-error-DDMMYYYY-HHmmss.log</summary>
    public string WriteCrashLog() =>
        Write(Path.Combine(Path.GetTempPath(), $"leap-error-{LeapTime.Format(_clock.Now, LeapTime.FileNameFormat)}.log"));

    private void Add(string level, string text, string? detail, DateTimeOffset? at = null)
    {
        var time = at ?? _clock.Now;
        lock (_gate) _entries.Add(new Entry(time, (long)(time - _started).TotalMilliseconds, level, Redact(text), detail));
    }

    private static string Raw(ExceptionDetails d) =>
        "    Raw .NET details:" + Environment.NewLine +
        string.Join(Environment.NewLine, d.Raw.Split('\n').Select(l => "      " + l.TrimEnd('\r')));

    private string Path_(string path)
    {
        if (!_redactPaths || string.IsNullOrEmpty(path)) return path;
        try { return "<root>/" + Path.GetRelativePath(_root, path).Replace('\\', '/'); }
        catch (ArgumentException) { return "<redacted>"; }
    }

    /// <summary>Hides the scan root and the user's home folder anywhere in a line (exception messages often contain paths).</summary>
    private string Redact(string text)
    {
        if (!_redactPaths || string.IsNullOrEmpty(text)) return text;
        if (_root.Length > 1) text = text.Replace(_root, "<root>", StringComparison.OrdinalIgnoreCase);
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        return string.IsNullOrEmpty(home) ? text : text.Replace(home, "<home>", StringComparison.OrdinalIgnoreCase);
    }
}
