using System.Reflection;
using Leap.Core;
using Leap.Engine.Abstractions;
using Leap.Engine.Diagnostics;

namespace Leap.Engine.Setup;

/// <summary>A problem with leap.json or a rules file that stops the run. Carries a stable error code (LEAP-E2xx).</summary>
public sealed class LeapSetupException(string code, string message, Exception? inner = null) : Exception(message, inner)
{
    public string Code { get; } = code;
}

/// <summary>Loads leap.json and the rule catalogs. Only file access is injected; nothing here knows about the CLI.</summary>
public sealed class SetupLoader(IFileSystem files, ILeapLogger log)
{
    public const string ConfigFileName = "leap.json";

    public LeapConfig LoadConfig(string root)
    {
        var path = Path.Combine(root, ConfigFileName);
        try
        {
            if (!files.FileExists(path))
            {
                log.Info("Settings         : none (built-in defaults)");
                return LeapConfig.Parse(null, path);
            }
            var config = LeapConfig.Parse(files.ReadAllText(path), path);
            log.Info($"Settings         : {path} (schema {config.SchemaVersion})");
            foreach (var w in config.Warnings) log.Warn(w);
            return config;
        }
        catch (FormatException ex)
        {
            throw new LeapSetupException(ErrorCodes.ConfigInvalid, $"leap.json is not valid JSON. {ex.Message}", ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new LeapSetupException(ErrorCodes.ConfigUnreadable, $"Could not read leap.json: {ex.Message}", ex);
        }
    }

    /// <summary>Built-in catalog first, then team catalogs (team rules override built-in ones with the same id + target).</summary>
    public RuleCatalog LoadRules(string root, LeapConfig config)
    {
        var catalog = new RuleCatalog();
        catalog.AddFromJson(BuiltInRules(), "built-in leap.rules.json");

        var rulesDir = Path.Combine(root, "rules");
        var teamFiles = config.RuleFiles.Select(f => Path.Combine(root, f))
            .Concat(files.DirectoryExists(rulesDir) ? files.EnumerateFiles(rulesDir, "*.rules.json", recursive: false) : [])
            .Select(f => Path.GetFullPath(f))
            .Distinct(StringComparer.OrdinalIgnoreCase);

        foreach (var file in teamFiles)
        {
            if (!files.FileExists(file))
            {
                var missing = $"leap.json lists rules file '{file}', but it does not exist; skipped.";
                config.Warnings.Add(missing);
                log.Warn(missing);
                continue;
            }
            try
            {
                catalog.AddFromJson(files.ReadAllText(file), file);
                log.Info($"Team rules       : {file}");
            }
            catch (FormatException ex)
            {
                throw new LeapSetupException(ErrorCodes.RulesInvalid, $"Rules file is not valid JSON. {ex.Message}", ex);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new LeapSetupException(ErrorCodes.RulesUnreadable, $"Could not read rules file '{file}': {ex.Message}", ex);
            }
        }

        foreach (var w in catalog.Warnings) log.Warn(w);
        log.Info($"Rules loaded     : {catalog.Rules.Count}");
        return catalog;
    }

    /// <summary>The catalog shipped inside Leap (embedded resource), so it always matches this Leap version.</summary>
    public static string BuiltInRules()
    {
        using var stream = typeof(SetupLoader).Assembly.GetManifestResourceStream("leap.rules.json")
            ?? throw new LeapSetupException(ErrorCodes.BuiltInRulesMissing, "Leap's built-in rule catalog is missing. Reinstall Leap.Tool.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
