using Leap.Core;
using Leap.Engine.Diagnostics;
using Leap.Engine.Reporting;

namespace Leap.Engine.Abstractions;

// ─────────────────────────────────────────────────────────────────────────────────────────────
// The contracts every part of Leap talks through. Implementations never reference each other
// directly, so any piece can be replaced (tests, new checks, new report formats, an IDE host)
// without touching the rest. Changing a member here is a breaking change: see VERSIONING.md.
// ─────────────────────────────────────────────────────────────────────────────────────────────

/// <summary>All file access. The default reads the real disk; tests use an in-memory one.</summary>
public interface IFileSystem
{
    bool FileExists(string path);
    bool DirectoryExists(string path);
    string ReadAllText(string path);
    string[] ReadAllLines(string path);
    /// <param name="skipDirectory">Return true to skip a folder and everything below it (node_modules, bin, obj…), so it is never walked.</param>
    IEnumerable<string> EnumerateFiles(string directory, string pattern, bool recursive, Func<string, bool>? skipDirectory = null);
    void WriteAllText(string path, string text);
}

/// <summary>Where Leap writes what it is doing. The default is <see cref="DiagnosticLog"/>; <see cref="NullLogger"/> discards.</summary>
public interface ILeapLogger
{
    void Info(string message);
    void Warn(string message);

    /// <summary>A problem with one project or file; the scan continues.</summary>
    void Issue(ScanIssue issue);

    /// <summary>A problem that stops the run.</summary>
    void Fatal(string errorCode, Exception exception);
}

/// <summary>
/// One kind of check run on every project. Phase 1 has two (packages, C# source); later phases add
/// more (JavaScript, SQL, vulnerabilities) by registering another IScanCheck, not by editing the scanner.
/// </summary>
public interface IScanCheck
{
    /// <summary>Short stable name, shown in logs and issues, e.g. "packages".</summary>
    string Name { get; }

    /// <summary>Finds problems in one project. Report recoverable problems through <see cref="ScanContext.Report"/> and keep going.</summary>
    IEnumerable<Finding> Run(ProjectInfo project, ScanContext context);
}

/// <summary>Reads the packages a project uses, for one ecosystem (NuGet, npm…). Register one reader per ecosystem.</summary>
public interface IPackageReader
{
    /// <summary>"nuget", "npm"… matches the "ecosystem" of package rules.</summary>
    string Ecosystem { get; }

    IReadOnlyList<PackageRef> Read(ProjectInfo project, ScanContext context);
}

/// <summary>One report format. Register a new one to add HTML, Markdown, JUnit… without touching existing writers.</summary>
public interface IReportWriter
{
    /// <summary>Name used with --format and in leap.json, lower case, e.g. "sarif".</summary>
    string Format { get; }

    string Write(ReportContext report);
}

/// <summary>
/// A project found under the scan root: a .csproj, .vbproj, .fsproj, .esproj (JavaScript / Angular / React),
/// .sqlproj (SQL Server database), or a folder with a package.json that no project file covers.
/// <see cref="Files"/> holds every file Leap reads that belongs to it (each file belongs to its nearest project only).
/// </summary>
public sealed record ProjectInfo(string Path, string Name, IReadOnlyList<string> Files)
{
    /// <summary>The project folder.</summary>
    public string Directory => System.IO.Path.GetDirectoryName(Path) ?? ".";

    /// <summary>True for a folder found only through its package.json.</summary>
    public bool IsFolder => System.IO.Path.GetFileName(Path).Equals("package.json", StringComparison.OrdinalIgnoreCase);

    /// <summary>C# files.</summary>
    public IReadOnlyList<string> SourceFiles => Files.Where(f => f.EndsWith(".cs", StringComparison.OrdinalIgnoreCase)).ToList();
}

/// <summary>What a check may use. Passed in, never looked up, so checks stay independent of each other.</summary>
public sealed class ScanContext(RuleCatalog catalog, LeapConfig config, IFileSystem files, IClock clock, Action<ScanIssue> report)
{
    public RuleCatalog Catalog { get; } = catalog;
    public LeapConfig Config { get; } = config;
    public IFileSystem Files { get; } = files;
    public IClock Clock { get; } = clock;

    /// <summary>Records a recoverable problem (with time, class, method and line) and lets the check continue.</summary>
    public void Report(string code, string stage, string path, Exception exception) =>
        report(ScanIssue.From(code, stage, path, exception, Clock));
}

/// <summary>Discards everything. Used when nobody asked for a log.</summary>
public sealed class NullLogger : ILeapLogger
{
    public static readonly NullLogger Instance = new();
    public void Info(string message) { }
    public void Warn(string message) { }
    public void Issue(ScanIssue issue) { }
    public void Fatal(string errorCode, Exception exception) { }
}

/// <summary>The real disk.</summary>
public sealed class PhysicalFileSystem : IFileSystem
{
    public static readonly PhysicalFileSystem Instance = new();
    public bool FileExists(string path) => File.Exists(path);
    public bool DirectoryExists(string path) => Directory.Exists(path);
    public string ReadAllText(string path) => File.ReadAllText(path);
    public string[] ReadAllLines(string path) => File.ReadAllLines(path);

    public IEnumerable<string> EnumerateFiles(string directory, string pattern, bool recursive, Func<string, bool>? skipDirectory = null)
    {
        // Own walk instead of SearchOption.AllDirectories: skipped folders are never entered, unreadable folders and
        // symbolic-link loops are ignored instead of failing the whole scan.
        var options = new EnumerationOptions { IgnoreInaccessible = true, RecurseSubdirectories = false, AttributesToSkip = FileAttributes.ReparsePoint };
        var pending = new Stack<string>();
        pending.Push(directory);
        while (pending.Count > 0)
        {
            var dir = pending.Pop();
            foreach (var file in Directory.EnumerateFiles(dir, pattern, options)) yield return file;
            if (!recursive) yield break;
            foreach (var sub in Directory.EnumerateDirectories(dir, "*", options))
                if (skipDirectory == null || !skipDirectory(sub)) pending.Push(sub);
        }
    }

    public void WriteAllText(string path, string text) => File.WriteAllText(path, text);
}
