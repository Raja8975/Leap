using System.Runtime.InteropServices;
using Leap.Core;
using Leap.Engine;
using Leap.Engine.Abstractions;
using Leap.Engine.Diagnostics;
using Leap.Engine.Help;
using Leap.Engine.Reporting;
using Leap.Engine.Scanning;
using Leap.Engine.Setup;

// The command line is only a host: it reads options, wires the engine together (LeapServices) and prints.
// All scanning, rules, reports and logging live in Leap.Engine behind interfaces.
//
// leap scan [path] [--format text|json|sarif] [--out file] [--fail-on none|required|any]
//                  [--log file] [--verbose] [--redact-paths] [--show-network]
if (args.Length == 0 || args[0] is "-h" or "--help" or "help")
{
    PrintHelp();
    return ExitCodes.Ok;
}
if (args[0] is "--version" or "version")
{
    PrintVersion();
    return ExitCodes.Ok;
}
if (args[0] is "explain" or "docs")
    return HelpCommand(args);
if (args[0] != "scan")
{
    Console.Error.WriteLine($"leap: '{args[0]}' is not a Leap command. Try:  leap scan   (or leap --help)");
    return ExitCodes.UsageError;
}

bool verbose = args.Contains("--verbose");
string? Option(string name)
{
    int i = Array.IndexOf(args, name);
    return i >= 0 && i + 1 < args.Length && !args[i + 1].StartsWith("--") ? args[i + 1] : null;
}

string root;
try
{
    root = Path.GetFullPath(args.Length > 1 && !args[1].StartsWith("--") ? args[1] : Directory.GetCurrentDirectory());
}
catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
{
    Console.Error.WriteLine($"leap: '{args[1]}' is not a valid folder path ({ex.Message}).");
    return ExitCodes.UsageError;
}

if (args.Contains("--show-network"))
{
    Console.WriteLine("Leap network plan: 0 requests. Phase 1 works fully offline; no code, file names or identity leave this machine.");
    return ExitCodes.Ok;
}

// ── Composition: the only place concrete types are chosen ────────────────────────────────
IClock clock = SystemClock.Instance;
IFileSystem files = PhysicalFileSystem.Instance;
var log = new DiagnosticLog(root, redactPaths: args.Contains("--redact-paths"), clock, files);
var services = LeapServices.CreateDefault(log, clock, files);
var logFile = Option("--log");

try
{
    if (!files.DirectoryExists(root))
    {
        Console.Error.WriteLine($"leap: folder not found: {root}");
        return ExitCodes.UsageError;
    }

    // 1. Settings and rules
    var setup = new SetupLoader(files, log);
    var config = setup.LoadConfig(root);
    log.UseTimeFormat(config.TimestampFormat, config.UseUtc);
    var catalog = setup.LoadRules(root, config);

    // 2. Report format is checked before scanning, against whatever writers are registered.
    var format = (Option("--format") ?? config.ReportFormat).ToLowerInvariant();
    if (!services.Reports.TryGet(format, out var writer))
    {
        Console.Error.WriteLine($"leap: unknown report format '{format}'. Available: {string.Join(", ", services.Reports.Formats)}.");
        return ExitCodes.UsageError;
    }

    // 3. Scan the whole solution. Problems in single projects/files are collected, not fatal.
    var scanner = new SolutionScanner(catalog, config, services);
    var findings = scanner.Scan(root);
    var warnings = config.Warnings.Concat(catalog.Warnings).Distinct().ToList();

    // 4. Report
    var report = writer.Write(new ReportContext(findings, root, clock.Now, scanner.Issues, warnings, config.TimestampFormat, config.UseUtc));
    var outFile = Option("--out");

    // Optional blue "▶ Leap" marker (disabled; see ReportContext). To enable, replace the two lines above with:
    // var outFile = Option("--out");
    // // Blue only on a real terminal: not in files, not when piped, not when NO_COLOR is set (no-color.org).
    // bool useColor = outFile == null && !Console.IsOutputRedirected && string.IsNullOrEmpty(Environment.GetEnvironmentVariable("NO_COLOR"))
    //                 && !args.Contains("--no-color");
    // var report = writer.Write(new ReportContext(findings, root, clock.Now, scanner.Issues, warnings, config.TimestampFormat, config.UseUtc, useColor));
    // and add to the help text:  --no-color   Plain text (also automatic in files, pipes and with NO_COLOR set)
    if (outFile != null)
    {
        try
        {
            files.WriteAllText(outFile, report);
            Console.WriteLine($"Leap: report saved to {Path.GetFullPath(outFile)} ({findings.Count} finding(s), {scanner.Issues.Count} issue(s)).");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return Fail(ExitCodes.UsageError, ErrorCodes.ReportUnwritable, $"Could not save the report to '{outFile}': {ex.Message}", ex);
        }
    }
    else Console.WriteLine(report);

    if (verbose)
        foreach (var issue in scanner.Issues)
            Console.Error.WriteLine($"[verbose] {log.Time(issue.Time)} {issue.Code} {issue.Stage} {issue.Path}{Environment.NewLine}{issue.Error?.Format("  ")}");

    if (logFile != null) Console.WriteLine($"Leap: diagnostic log saved to {log.Write(logFile)}");

    // 5. Exit code for CI
    var failOn = (Option("--fail-on") ?? config.FailOn).ToLowerInvariant();
    bool fail = failOn switch
    {
        "any" => findings.Count > 0,
        "required" => findings.Any(f => f.Safety == Safety.Required),
        _ => false,
    };
    return fail ? ExitCodes.FindingsFailed : ExitCodes.Ok;
}
catch (LeapSetupException ex)
{
    return Fail(ExitCodes.UsageError, ex.Code, ex.Message, ex);
}
catch (Exception ex)
{
    // Last line of defence: never a raw crash on screen. A short, calm message here; every detail goes to the log.
    return Fail(ExitCodes.InternalError, ErrorCodes.Unexpected, "Leap hit an unexpected problem. Your code is fine; this is a Leap bug.", ex);
}

int Fail(int exitCode, string errorCode, string message, Exception ex)
{
    log.Fatal(errorCode, ex);
    var details = ExceptionDetails.From(ex.InnerException ?? ex);
    Console.Error.WriteLine($"leap: {errorCode} ({log.Time(clock.Now)}): {message}");
    if (ErrorCodes.All.TryGetValue(errorCode, out var help)) Console.Error.WriteLine($"      What to do: {help.WhatToDo}");
    if (exitCode == ExitCodes.InternalError && details.LeapOrigin is { } at)
        Console.Error.WriteLine($"      Where: class {at.Class} | method {at.Method} | line {at.LineText}");
    if (verbose) Console.Error.WriteLine(details.Format("      "));

    string written;
    try
    {
        written = logFile != null ? log.Write(logFile) : log.WriteCrashLog();
    }
    catch (Exception logEx)
    {
        Console.Error.WriteLine($"leap: the diagnostic log could not be saved either ({logEx.Message}). Run again with --verbose and copy the output.");
        return exitCode;
    }
    Console.Error.WriteLine($"      Details: {written}");
    if (exitCode == ExitCodes.InternalError)
        Console.Error.WriteLine("      To report it, attach that file. It has no source code; add --redact-paths to hide folder names.");
    return exitCode;
}

// leap explain LEAP301  → plain explanation in the terminal (offline)
// leap docs [--out dir] → one Markdown help page per rule (default: docs/rules)
static int HelpCommand(string[] args)
{
    try
    {
        var root = Directory.GetCurrentDirectory();
        var setup = new SetupLoader(PhysicalFileSystem.Instance, NullLogger.Instance);
        var catalog = setup.LoadRules(root, setup.LoadConfig(root));

        if (args[0] == "explain")
        {
            if (args.Length < 2)
            {
                Console.Error.WriteLine("leap: which rule? Example:  leap explain LEAP301");
                return ExitCodes.UsageError;
            }
            var text = RuleHelp.Explain(catalog, args[1]);
            if (text == null)
            {
                Console.Error.WriteLine($"leap: no rule called '{args[1]}'. Run 'leap docs' to list every rule.");
                return ExitCodes.UsageError;
            }
            Console.WriteLine(text);
            return ExitCodes.Ok;
        }

        int i = Array.IndexOf(args, "--out");
        var dir = Path.GetFullPath(i >= 0 && i + 1 < args.Length ? args[i + 1] : Path.Combine("docs", "rules"));
        var count = RuleHelp.WriteAll(catalog, dir, PhysicalFileSystem.Instance);
        Console.WriteLine($"Leap: {count} rule pages written to {dir} (index: README.md).");
        return ExitCodes.Ok;
    }
    catch (LeapSetupException ex)
    {
        Console.Error.WriteLine($"leap: {ex.Code}: {ex.Message}");
        return ExitCodes.UsageError;
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
    {
        Console.Error.WriteLine($"leap: {ErrorCodes.ReportUnwritable}: could not write the help pages ({ex.Message}).");
        return ExitCodes.UsageError;
    }
}

static void PrintVersion()
{
    Console.WriteLine($"leap {LeapVersion.Product}");
    Console.WriteLine($"  leap.json schema : {LeapVersion.ConfigSchema}");
    Console.WriteLine($"  rules schema     : {LeapVersion.RulesSchema}");
    Console.WriteLine($"  report schema    : {LeapVersion.ReportSchema}");
    Console.WriteLine($"  log format       : {LeapVersion.LogFormat}");
    Console.WriteLine($"  commit           : {LeapVersion.Commit ?? "n/a"}");
    Console.WriteLine($"  .NET runtime     : {RuntimeInformation.FrameworkDescription}");
}

static void PrintHelp() => Console.WriteLine("""
    Leap: find upgrade breaks, errors and security issues, with the fix.

    Usage:
      leap scan [path] [options]
      leap explain <RULE>            Plain explanation of a rule, e.g. leap explain LEAP301
      leap docs [--out <dir>]        Write one help page per rule (default: docs/rules)
      leap --version

    Options:
      --format <text|json|sarif>     Report format (default: from leap.json, else text)
      --out <file>                   Save the report to a file instead of the console
      --fail-on <none|required|any>  Exit code 1 when matching findings exist (CI)
      --log <file>                   Save a diagnostic log (attach it when reporting an issue)
      --verbose                      Print full error details: class, method, line, stack trace
      --redact-paths                 Hide folder names in the diagnostic log
      --show-network                 Print every network request Leap would make (Phase 1: none)

    Exit codes:
      0  scan finished, nothing matched --fail-on
      1  scan finished, findings matched --fail-on
      2  usage error (bad option, unreadable or invalid leap.json / rules file)
      3  unexpected Leap error (a diagnostic log is saved automatically)

    Times are shown as DD-MM-YYYY HH:mm:ss (24-hour); change it in leap.json "log".
    Settings: leap.json at the solution root. Rules: rules/*.rules.json.
    No API key, account or network is needed to run Leap.
    """);
