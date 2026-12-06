using Leap.Core;
using Leap.Engine.Abstractions;
using Leap.Engine.Diagnostics;

namespace Leap.Engine.Scanning;

/// <summary>
/// npm packages (Angular, AngularJS, React, jQuery, Bootstrap…) from every package.json that belongs to the project,
/// e.g. a SPA "ClientApp" folder inside an ASP.NET Core project or an .esproj. Exact versions come from package-lock.json.
/// </summary>
public sealed class NpmPackageReader : IPackageReader
{
    public string Ecosystem => Ecosystems.Npm;

    public IReadOnlyList<PackageRef> Read(ProjectInfo project, ScanContext context)
    {
        var result = new List<PackageRef>();
        foreach (var manifest in project.Files.Where(NpmManifest.IsManifest))
        {
            try
            {
                var lockFile = Path.Combine(Path.GetDirectoryName(manifest) ?? ".", "package-lock.json");
                string? lockText = null;
                if (context.Files.FileExists(lockFile))
                {
                    try { lockText = context.Files.ReadAllText(lockFile); }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                    {
                        context.Report(ErrorCodes.ReadPackageManifest, "read-package-lock (using package.json ranges)", lockFile, ex);
                    }
                }
                result.AddRange(NpmManifest.Read(manifest, context.Files.ReadAllText(manifest), lockText));
            }
            catch (Exception ex) when (ex is FormatException or IOException or UnauthorizedAccessException)
            {
                context.Report(ErrorCodes.ReadPackageManifest, "read-package-json", manifest, ex);
            }
        }
        return result;
    }
}
