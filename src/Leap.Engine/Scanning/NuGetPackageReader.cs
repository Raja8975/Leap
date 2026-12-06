using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using Leap.Core;
using Leap.Engine.Abstractions;
using Leap.Engine.Diagnostics;

namespace Leap.Engine.Scanning;

/// <summary>
/// NuGet packages of a .NET project, whatever style it uses:
/// <list type="number">
/// <item>obj/project.assets.json: exact versions after a restore (SDK-style and PackageReference projects);</item>
/// <item>PackageReference items in the project file, with versions from Directory.Packages.props (central package management);</item>
/// <item>packages.config: classic .NET Framework projects (ASP.NET MVC 5, Web Forms, WinForms, WPF).</item>
/// </list>
/// A corrupt file is reported and the next source is used, so a project is never skipped.
/// </summary>
public sealed class NuGetPackageReader : IPackageReader
{
    public string Ecosystem => Ecosystems.NuGet;

    public IReadOnlyList<PackageRef> Read(ProjectInfo project, ScanContext context)
    {
        if (project.IsFolder) return [];
        var ext = Path.GetExtension(project.Path).ToLowerInvariant();
        if (ext is ".esproj" or ".sqlproj") return [];   // no NuGet references to check in these

        var fromAssets = FromAssets(project, context);
        if (fromAssets != null) return fromAssets;

        var result = FromProjectFile(project, context);
        result.AddRange(FromPackagesConfig(project, context));
        return result;
    }

    private static List<PackageRef>? FromAssets(ProjectInfo project, ScanContext context)
    {
        var assets = Path.Combine(project.Directory, "obj", "project.assets.json");
        if (!context.Files.FileExists(assets)) return null;
        try
        {
            using var doc = JsonDocument.Parse(context.Files.ReadAllText(assets));
            var lines = SafeLines(project.Path, context);
            var result = new List<PackageRef>();
            if (doc.RootElement.TryGetProperty("libraries", out var libraries))
            {
                foreach (var lib in libraries.EnumerateObject())
                {
                    if (lib.Value.TryGetProperty("type", out var type) && type.GetString() != "package") continue;
                    var parts = lib.Name.Split('/');   // "Name/Version"
                    if (parts.Length == 2) result.Add(new PackageRef(Ecosystems.NuGet, parts[0], parts[1], project.Path, LineOf(lines, parts[0])));
                }
            }
            return result;
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            context.Report(ErrorCodes.ReadAssets, "read-assets (falling back to the project file)", assets, ex);
            return null;
        }
    }

    private static List<PackageRef> FromProjectFile(ProjectInfo project, ScanContext context)
    {
        var result = new List<PackageRef>();
        try
        {
            var text = context.Files.ReadAllText(project.Path);
            var lines = text.Split('\n');
            Dictionary<string, string>? central = null;
            foreach (var reference in XDocument.Parse(text).Descendants().Where(e => e.Name.LocalName == "PackageReference"))
            {
                var name = (string?)reference.Attribute("Include") ?? (string?)reference.Attribute("Update");
                if (name == null) continue;
                var version = (string?)reference.Attribute("Version") ?? (string?)reference.Attribute("VersionOverride")
                              ?? reference.Elements().FirstOrDefault(e => e.Name.LocalName == "Version")?.Value;
                if (version == null)
                {
                    central ??= CentralVersions(project, context);
                    central.TryGetValue(name, out version);
                }
                result.Add(new PackageRef(Ecosystems.NuGet, name, version ?? "", project.Path, LineOf(lines, name)));
            }
        }
        catch (Exception ex) when (ex is XmlException or IOException or UnauthorizedAccessException)
        {
            context.Report(ErrorCodes.ReadProject, "read-project", project.Path, ex);
        }
        return result;
    }

    /// <summary>Directory.Packages.props in the project folder or any folder above it (nearest wins).</summary>
    private static Dictionary<string, string> CentralVersions(ProjectInfo project, ScanContext context)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (var dir = project.Directory; !string.IsNullOrEmpty(dir); dir = Path.GetDirectoryName(dir))
        {
            var props = Path.Combine(dir, "Directory.Packages.props");
            if (!context.Files.FileExists(props)) continue;
            try
            {
                foreach (var pv in XDocument.Parse(context.Files.ReadAllText(props)).Descendants().Where(e => e.Name.LocalName == "PackageVersion"))
                {
                    var name = (string?)pv.Attribute("Include");
                    var version = (string?)pv.Attribute("Version");
                    if (name != null && version != null) result.TryAdd(name, version);
                }
            }
            catch (Exception ex) when (ex is XmlException or IOException or UnauthorizedAccessException)
            {
                context.Report(ErrorCodes.ReadProject, "read-central-versions", props, ex);
            }
            break;
        }
        return result;
    }

    private static IEnumerable<PackageRef> FromPackagesConfig(ProjectInfo project, ScanContext context)
    {
        var config = Path.Combine(project.Directory, "packages.config");
        if (!context.Files.FileExists(config)) return [];
        try
        {
            var text = context.Files.ReadAllText(config);
            var lines = text.Split('\n');
            return XDocument.Parse(text).Descendants().Where(e => e.Name.LocalName == "package")
                .Select(e => ((string?)e.Attribute("id"), (string?)e.Attribute("version")))
                .Where(p => p.Item1 != null)
                .Select(p => new PackageRef(Ecosystems.NuGet, p.Item1!, p.Item2 ?? "", config, LineOf(lines, "\"" + p.Item1 + "\"")))
                .ToList();
        }
        catch (Exception ex) when (ex is XmlException or IOException or UnauthorizedAccessException)
        {
            context.Report(ErrorCodes.ReadProject, "read-packages-config", config, ex);
            return [];
        }
    }

    private static string[] SafeLines(string file, ScanContext context)
    {
        try { return context.Files.ReadAllLines(file); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return []; }
    }

    private static int LineOf(string[] lines, string text)
    {
        for (int i = 0; i < lines.Length; i++)
            if (lines[i].Contains(text, StringComparison.OrdinalIgnoreCase)) return i + 1;
        return 1;
    }
}
