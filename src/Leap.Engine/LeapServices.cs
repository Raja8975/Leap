using Leap.Core;
using Leap.Engine.Abstractions;
using Leap.Engine.Checks;
using Leap.Engine.Reporting;
using Leap.Engine.Scanning;

namespace Leap.Engine;

/// <summary>
/// The one place where Leap's parts are wired together (composition root). No DI container and no extra dependency:
/// plain constructor injection. Hosts (CLI today; MCP server, IDE extensions later) call <see cref="CreateDefault"/> and
/// replace any part they need, e.g. a fake file system in tests, an extra check, or another report format.
/// </summary>
public sealed class LeapServices
{
    public LeapServices(IFileSystem files, IClock clock, ILeapLogger logger, IReadOnlyList<IScanCheck> checks, ReportWriterRegistry reports)
    {
        Files = files ?? throw new ArgumentNullException(nameof(files));
        Clock = clock ?? throw new ArgumentNullException(nameof(clock));
        Logger = logger ?? throw new ArgumentNullException(nameof(logger));
        Checks = checks ?? throw new ArgumentNullException(nameof(checks));
        Reports = reports ?? throw new ArgumentNullException(nameof(reports));
    }

    public IFileSystem Files { get; }
    public IClock Clock { get; }
    public ILeapLogger Logger { get; }
    public IReadOnlyList<IScanCheck> Checks { get; }
    public ReportWriterRegistry Reports { get; }

    /// <summary>The standard Leap: real disk, real clock, package (NuGet + npm), C#, web and SQL checks, text / json / sarif reports.</summary>
    public static LeapServices CreateDefault(ILeapLogger? logger = null, IClock? clock = null, IFileSystem? files = null) =>
        new(files ?? PhysicalFileSystem.Instance,
            clock ?? SystemClock.Instance,
            logger ?? NullLogger.Instance,
            DefaultChecks(),
            ReportWriterRegistry.CreateDefault());

    public static IReadOnlyList<IScanCheck> DefaultChecks() =>
        [
            new PackageCheck([new NuGetPackageReader(), new NpmPackageReader()]),
            new CSharpSourceCheck(),
            new TextRulesCheck(),
        ];

    /// <summary>Copy with some parts replaced; the rest stays as is.</summary>
    public LeapServices With(IFileSystem? files = null, IClock? clock = null, ILeapLogger? logger = null,
        IReadOnlyList<IScanCheck>? checks = null, ReportWriterRegistry? reports = null) =>
        new(files ?? Files, clock ?? Clock, logger ?? Logger, checks ?? Checks, reports ?? Reports);
}
