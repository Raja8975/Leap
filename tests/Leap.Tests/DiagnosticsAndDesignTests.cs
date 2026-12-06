using System.Runtime.CompilerServices;
using Leap.Core;
using Leap.Engine;
using Leap.Engine.Abstractions;
using Leap.Engine.Diagnostics;
using Leap.Engine.Reporting;
using Leap.Engine.Scanning;
using Xunit;

namespace Leap.Tests;

/// <summary>Timestamps, class/method/line breakdown, versioning, and loose coupling (every part replaceable).</summary>
public class DiagnosticsAndDesignTests
{
    private static readonly DateTimeOffset At = new(2026, 11, 14, 18, 42, 7, TimeSpan.FromHours(5.5));

    // ── Time format ───────────────────────────────────────────────────────────

    [Fact]
    public void Times_are_day_month_year_and_24_hour()
    {
        Assert.Equal("14-11-2026 18:42:07", LeapTime.Format(At));
        Assert.Equal("14-11-2026 13:12:07", LeapTime.Format(At, utc: true));
        Assert.Equal("14112026-184207", LeapTime.Format(At, LeapTime.FileNameFormat));
        Assert.Equal("+05:30", LeapTime.Offset(At));
    }

    [Fact]
    public void Time_format_is_configurable_and_bad_patterns_fall_back()
    {
        var config = LeapConfig.Parse("""{ "log": { "timestampFormat": "ddMMyyyy HH:mm:ss", "timeZone": "utc" } }""");
        Assert.Equal("ddMMyyyy HH:mm:ss", config.TimestampFormat);
        Assert.True(config.UseUtc);

        var bad = LeapConfig.Parse("""{ "log": { "timestampFormat": "no date here" } }""");
        Assert.Equal(LeapTime.DefaultFormat, bad.TimestampFormat);
        Assert.Contains(bad.Warnings, w => w.Contains("timestampFormat"));
    }

    [Fact]
    public void Log_lines_carry_the_timestamp()
    {
        var log = new DiagnosticLog("/sln", redactPaths: false, new FixedClock(At), new InMemoryFileSystem());
        log.Info("hello");
        Assert.Contains("14-11-2026 18:42:07 | +     0 ms | INFO  | hello", log.Render());
        Assert.Contains("Started          : 14-11-2026 18:42:07 (local, UTC+05:30)", log.Render());
    }

    // ── Class / method / line ─────────────────────────────────────────────────

    [Fact]
    public void Exception_gives_class_method_and_line_separately()
    {
        var details = ExceptionDetails.From(Catch(Thrower.Fail));

        Assert.Equal("Leap.Tests.Thrower", details.ThrownAt!.Class);
        Assert.Equal("Fail", details.ThrownAt.Method);
        Assert.True(details.ThrownAt.Line > 0, "line numbers need the embedded PDB");
        Assert.Equal("DiagnosticsAndDesignTests.cs", details.ThrownAt.File);
        Assert.Contains("Class      : Leap.Tests.Thrower", details.Format());
        Assert.Contains("Method     : Fail", details.Format());
    }

    [Fact]
    public async Task Async_and_lambda_frames_show_the_names_the_developer_wrote()
    {
        Exception? caught = null;
        try { await Thrower.FailAsync(); }
        catch (Exception ex) { caught = ex; }

        var frame = ExceptionDetails.From(caught!).ThrownAt!;
        Assert.Equal("Leap.Tests.Thrower", frame.Class);   // not "<FailAsync>d__1"
        Assert.Equal("FailAsync", frame.Method);           // not "MoveNext"

        var lambda = ExceptionDetails.From(Catch(Thrower.FailInLambda)).ThrownAt!;
        Assert.Equal("Leap.Tests.Thrower", lambda.Class);  // not "<>c"
        Assert.Equal("FailInLambda (lambda)", lambda.Method);
    }

    [Fact]
    public void Inner_exceptions_are_kept()
    {
        var details = ExceptionDetails.From(Catch(Thrower.FailWrapped));
        Assert.Single(details.Inner);
        Assert.Equal("System.IO.IOException", details.RootCause.Type);
        Assert.Contains("Inner exception 1 of 1", details.Format());
    }

    [Fact]
    public void Never_thrown_exception_does_not_break_the_breakdown()
    {
        var details = ExceptionDetails.From(new IOException("locked"));
        Assert.Null(details.ThrownAt);
        Assert.Contains("not available", details.Format());
    }

    [Fact]
    public void Scan_issue_in_log_shows_time_class_method_and_line()
    {
        var log = new DiagnosticLog("/sln", redactPaths: false, new FixedClock(At), new InMemoryFileSystem());
        log.Issue(ScanIssue.From("LEAP-E199", "analyse-source", "/sln/A.cs", Catch(Thrower.Fail), new FixedClock(At)));
        var text = log.Render();

        Assert.Contains("14-11-2026 18:42:07 | +     0 ms | ERROR | LEAP-E199 | analyse-source | /sln/A.cs", text);
        Assert.Contains("Class      : Leap.Tests.Thrower", text);
        Assert.Contains("Method     : Fail", text);
        Assert.Contains("Line       : ", text);
        Assert.Contains("Raw .NET details:", text);
    }

    // ── Versioning ────────────────────────────────────────────────────────────

    [Fact]
    public void Rules_file_for_a_newer_major_schema_is_skipped_with_a_clear_warning()
    {
        var catalog = new RuleCatalog();
        catalog.AddFromJson("""{ "schemaVersion": "2.0", "rules": [ { "id": "X1", "kind": "namespace-moved", "from": "A", "to": "B", "message": "m" } ] }""", "future.rules.json");

        Assert.Empty(catalog.Rules);
        Assert.Contains(catalog.Warnings, w => w.Contains("newer Leap") && w.Contains("skipped"));
    }

    [Fact]
    public void Newer_minor_schema_is_read_and_old_files_without_version_still_work()
    {
        var catalog = new RuleCatalog();
        catalog.AddFromJson("""{ "schemaVersion": "1.4", "rules": [ { "id": "X1", "kind": "namespace-moved", "from": "A", "to": "B", "message": "m" } ] }""", "a");
        catalog.AddFromJson("""{ "schema": "1.0", "rules": [ { "id": "X2", "kind": "namespace-moved", "from": "C", "to": "D", "message": "m" } ] }""", "b");
        catalog.AddFromJson("""{ "rules": [ { "id": "X3", "kind": "namespace-moved", "from": "E", "to": "F", "message": "m" } ] }""", "c");

        Assert.Equal(3, catalog.Rules.Count);
        Assert.Single(catalog.Warnings, w => w.Contains("1.4"));
    }

    [Fact]
    public void Json_report_declares_its_schema_and_leap_version()
    {
        var json = new JsonReportWriter().Write(new ReportContext([], "/x", At));
        Assert.Contains("\"reportSchemaVersion\": \"1.0\"", json);
        Assert.Contains("\"leapVersion\"", json);
        Assert.Contains("\"generatedAt\": \"14-11-2026 18:42:07\"", json);
    }

    // ── Loose coupling ────────────────────────────────────────────────────────

    [Fact]
    public void Scanner_runs_on_any_file_system_without_touching_the_disk()
    {
        var fs = new InMemoryFileSystem()
            .Add("/sln/Api/Api.csproj", """<Project><ItemGroup><PackageReference Include="System.Data.SqlClient" Version="4.8.6" /></ItemGroup></Project>""")
            .Add("/sln/Api/Program.cs", "using Microsoft.AspNetCore.Mvc.Versioning;");
        var services = LeapServices.CreateDefault(files: fs, clock: new FixedClock(At));
        var catalog = RuleCatalog.FromJson(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "leap.rules.json")));

        var findings = new SolutionScanner(catalog, new LeapConfig(), services).Scan("/sln");

        Assert.Contains(findings, f => f.RuleId == "LEAP410");
        Assert.Contains(findings, f => f.RuleId == "LEAP305");
    }

    [Fact]
    public void A_failing_check_is_isolated_and_reported_with_its_location()
    {
        var fs = new InMemoryFileSystem().Add("/sln/Api/Api.csproj", "<Project />");
        var services = LeapServices.CreateDefault(files: fs, clock: new FixedClock(At))
            .With(checks: [new BrokenCheck(), new OneFindingCheck()]);
        var scanner = new SolutionScanner(new RuleCatalog(), new LeapConfig(), services);

        var findings = scanner.Scan("/sln");

        Assert.Single(findings);                                              // the healthy check still ran
        var issue = Assert.Single(scanner.Issues);
        Assert.Equal(ErrorCodes.CheckFailed, issue.Code);
        Assert.Equal("check 'broken'", issue.Stage);
        Assert.Equal("Leap.Tests.BrokenCheck", issue.Error!.LeapOrigin!.Class);
        Assert.Equal("Run", issue.Error.LeapOrigin.Method);
    }

    [Fact]
    public void New_report_formats_plug_in_without_changing_leap()
    {
        var registry = ReportWriterRegistry.CreateDefault().Register(new CountReportWriter());
        Assert.True(registry.TryGet("count", out var writer));
        Assert.Equal("0 finding(s)", writer.Write(new ReportContext([], "/x", At)));
        Assert.Contains("sarif", registry.Formats);
    }

    private static Exception Catch(Action action)
    {
        try { action(); }
        catch (Exception ex) { return ex; }
        throw new InvalidOperationException("expected an exception");
    }
}

// ── Test doubles: everything Leap needs is an interface, so these are tiny ──────────────

internal sealed class FixedClock(DateTimeOffset now) : IClock
{
    public DateTimeOffset Now => now;
}

internal sealed class InMemoryFileSystem : IFileSystem
{
    private readonly Dictionary<string, string> _files = new(StringComparer.OrdinalIgnoreCase);

    public InMemoryFileSystem Add(string path, string text)
    {
        _files[N(path)] = text;
        return this;
    }

    public bool FileExists(string path) => _files.ContainsKey(N(path));
    public bool DirectoryExists(string path) => _files.Keys.Any(k => k.StartsWith(N(path).TrimEnd('/') + "/", StringComparison.OrdinalIgnoreCase));
    public string ReadAllText(string path) => _files.TryGetValue(N(path), out var t) ? t : throw new FileNotFoundException(path);
    public string[] ReadAllLines(string path) => ReadAllText(path).Split('\n');
    public void WriteAllText(string path, string text) => _files[N(path)] = text;

    public IEnumerable<string> EnumerateFiles(string directory, string pattern, bool recursive, Func<string, bool>? skipDirectory = null)
    {
        var dir = N(directory).TrimEnd('/') + "/";
        var suffix = pattern.TrimStart('*');
        return _files.Keys.Where(k => k.StartsWith(dir, StringComparison.OrdinalIgnoreCase)
                                      && k.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)
                                      && (recursive || !k[dir.Length..].Contains('/'))
                                      && (skipDirectory == null || !ParentDirs(dir, k).Any(skipDirectory))).ToList();
    }

    private static IEnumerable<string> ParentDirs(string root, string file)
    {
        var rest = file[root.Length..].Split('/');
        var current = root.TrimEnd('/');
        for (int i = 0; i < rest.Length - 1; i++) yield return current = current + "/" + rest[i];
    }

    /// <summary>Paths in either style ("C:\sln\x" from Path APIs on Windows, "/sln/x" in tests) map to one key.</summary>
    private static string N(string path)
    {
        var p = path.Replace('\\', '/');
        int colon = p.IndexOf(':');
        return colon == 1 ? p[2..] : p;
    }
}

internal sealed class BrokenCheck : IScanCheck
{
    public string Name => "broken";
    public IEnumerable<Finding> Run(ProjectInfo project, ScanContext context) => throw new InvalidOperationException("bug in a check");
}

internal sealed class OneFindingCheck : IScanCheck
{
    public string Name => "one";
    public IEnumerable<Finding> Run(ProjectInfo project, ScanContext context) =>
        [new Finding { RuleId = "T1", Project = project.Name, File = project.Path, Line = 1, Message = "m" }];
}

internal sealed class CountReportWriter : IReportWriter
{
    public string Format => "count";
    public string Write(ReportContext report) => $"{report.Findings.Count} finding(s)";
}

internal static class Thrower
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void Fail() => throw new InvalidOperationException("boom");

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task FailAsync()
    {
        await Task.Yield();
        throw new InvalidOperationException("boom async");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void FailInLambda()
    {
        Action run = () => throw new InvalidOperationException("boom lambda");
        run();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void FailWrapped()
    {
        try { throw new IOException("disk"); }
        catch (IOException ex) { throw new InvalidOperationException("wrapped", ex); }
    }
}
