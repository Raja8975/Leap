using Leap.Core;
using Leap.Engine.Abstractions;
using Leap.Engine.Diagnostics;

namespace Leap.Engine.Scanning;

/// <summary>
/// Walks a solution folder once and runs every registered <see cref="IScanCheck"/> on every project.
/// Projects: .csproj, .vbproj, .fsproj, .esproj (Angular / React / JavaScript in Visual Studio), .sqlproj (SQL Server),
/// and folders with a package.json that no project file covers. Each file belongs to its nearest project only,
/// so a ClientApp with its own .esproj is not scanned twice.
/// The scanner knows nothing about C#, HTML or packages: those are checks plugged in through <see cref="LeapServices"/>.
/// A problem in one project, file or check never stops the scan. Reads files only; never opens a network connection.
/// </summary>
public sealed class SolutionScanner
{
    /// <summary>Project file types Leap recognises. Adding one here is all a new Microsoft project type needs.</summary>
    public static readonly IReadOnlyList<string> ProjectExtensions = [".csproj", ".vbproj", ".fsproj", ".esproj", ".sqlproj"];

    private readonly RuleCatalog _catalog;
    private readonly LeapConfig _config;
    private readonly LeapServices _services;
    private readonly List<ScanIssue> _issues = new();

    public SolutionScanner(RuleCatalog catalog, LeapConfig config)
        : this(catalog, config, LeapServices.CreateDefault()) { }

    public SolutionScanner(RuleCatalog catalog, LeapConfig config, LeapServices services)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        _config = config ?? throw new ArgumentNullException(nameof(config));
        _services = services ?? throw new ArgumentNullException(nameof(services));
    }

    /// <summary>Projects, files or checks Leap could not complete. Shown at the end of the report and written to the log.</summary>
    public IReadOnlyList<ScanIssue> Issues => _issues;

    public int ProjectsScanned { get; private set; }
    public int FilesScanned { get; private set; }

    public List<Finding> Scan(string root)
    {
        var files = _services.Files;
        var log = _services.Logger;
        if (!files.DirectoryExists(root))
            throw new DirectoryNotFoundException($"Folder not found: {root}");

        var context = new ScanContext(_catalog, _config, files, _services.Clock, Record);
        var findings = new List<Finding>();

        List<string> all;
        try
        {
            // Exclusions are matched on the path relative to the scan root, so a root like C:\dist\app still works.
            all = files.EnumerateFiles(root, "*", recursive: true, skipDirectory: d => _config.IsExcluded(Relative(root, d) + "/"))
                       .Where(f => !_config.IsExcluded(Relative(root, f)) && IsInteresting(f))
                       .ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            context.Report(ErrorCodes.FindProjects, "find-projects", root, ex);
            return findings;
        }

        var projects = Projects(all);
        log.Info($"Projects found   : {projects.Count} ({string.Join(", ", projects.GroupBy(p => Kind(p.Path)).Select(g => $"{g.Count()} {g.Key}"))})");
        log.Info($"Checks           : {string.Join(", ", _services.Checks.Select(c => c.Name))}");
        if (projects.Count == 0) log.Warn("No project files or package.json found under the scan root. Is this the solution folder?");

        foreach (var project in projects)
        {
            ProjectsScanned++;
            FilesScanned += project.Files.Count;

            foreach (var check in _services.Checks)
            {
                try
                {
                    findings.AddRange(check.Run(project, context).ToList()); // ToList: run now, inside this try
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    // A broken check loses only its own findings for this project.
                    context.Report(ErrorCodes.CheckFailed, $"check '{check.Name}'", project.Path, ex);
                }
            }
        }

        log.Info($"Scanned          : {ProjectsScanned} project(s), {FilesScanned} file(s), {findings.Count} raw finding(s), {_issues.Count} issue(s)");

        return findings
            .Where(f => _config.IsEnabled(f.RuleId))
            .DistinctBy(f => (f.RuleId, f.File, f.Line))
            .OrderBy(f => f.Project).ThenBy(f => f.File).ThenBy(f => f.Line)
            .ToList();
    }

    /// <summary>Project files plus package.json folders not covered by a project; every file assigned to its nearest one.</summary>
    private static List<ProjectInfo> Projects(List<string> all)
    {
        var roots = all.Where(f => ProjectExtensions.Contains(Path.GetExtension(f).ToLowerInvariant())).ToList();
        var projectDirs = roots.Select(Dir).ToHashSet(StringComparer.OrdinalIgnoreCase);
        roots.AddRange(all.Where(f => NpmManifest.IsManifest(f) && !projectDirs.Contains(Dir(f))));

        // Deepest folders first, so each file is claimed by its nearest project.
        var byDepth = roots.OrderByDescending(r => Dir(r).Length).ThenBy(r => r, StringComparer.OrdinalIgnoreCase).ToList();
        var owned = byDepth.ToDictionary(r => r, _ => new List<string>(), StringComparer.OrdinalIgnoreCase);

        foreach (var file in all)
        {
            var dir = Dir(file);
            var owner = byDepth.FirstOrDefault(r => IsUnder(dir, Dir(r)));
            if (owner != null) owned[owner].Add(file);
        }

        return roots.OrderBy(r => r, StringComparer.OrdinalIgnoreCase)
            .Select(r => new ProjectInfo(r, Name(r), owned[r]))
            .ToList();
    }

    private static bool IsInteresting(string file)
    {
        var ext = Path.GetExtension(file).ToLowerInvariant();
        var name = Path.GetFileName(file);
        return ProjectExtensions.Contains(ext) || ext == ".cs" || FileLanguages.Of(file) != null
               || name.Equals("package.json", StringComparison.OrdinalIgnoreCase)
               || name.Equals("package-lock.json", StringComparison.OrdinalIgnoreCase)
               || name.Equals("packages.config", StringComparison.OrdinalIgnoreCase)
               || name.Equals("Directory.Packages.props", StringComparison.OrdinalIgnoreCase);
    }

    private static string Relative(string root, string path)
    {
        try { return "/" + Path.GetRelativePath(root, path).Replace('\\', '/'); }
        catch (ArgumentException) { return path.Replace('\\', '/'); }
    }

    private static string Dir(string file) => (Path.GetDirectoryName(file) ?? ".").Replace('\\', '/').TrimEnd('/');

    private static bool IsUnder(string dir, string root) =>
        dir.Equals(root, StringComparison.OrdinalIgnoreCase) || dir.StartsWith(root + "/", StringComparison.OrdinalIgnoreCase);

    private static string Name(string root) =>
        NpmManifest.IsManifest(root) ? Path.GetFileName(Path.GetDirectoryName(root) ?? "app") + " (npm)" : Path.GetFileNameWithoutExtension(root);

    private static string Kind(string root) =>
        NpmManifest.IsManifest(root) ? "npm folder" : Path.GetExtension(root).ToLowerInvariant().TrimStart('.');

    private void Record(ScanIssue issue)
    {
        lock (_issues) _issues.Add(issue);
        _services.Logger.Issue(issue);
    }
}
