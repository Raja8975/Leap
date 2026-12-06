using Leap.Core;
using Leap.Engine;
using Leap.Engine.Diagnostics;
using Leap.Engine.Scanning;
using Xunit;

namespace Leap.Tests;

/// <summary>Razor, Blazor, Web Forms, HTML, CSS, JavaScript/TypeScript (jQuery, AngularJS, Angular, React), SQL Server and npm.</summary>
public class WebAndSqlTests
{
    private static readonly RuleCatalog BuiltIn =
        RuleCatalog.FromJson(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "leap.rules.json")));

    private static List<string> Ids(string path, string text, bool razorUsings = false) =>
        TextRuleEngine.Scan(path, text, BuiltIn.Rules, razorUsings).Select(m => m.Rule.Id).ToList();

    [Fact]
    public void Built_in_catalog_loads_without_warnings()
    {
        Assert.Empty(BuiltIn.Warnings);
        Assert.Contains(BuiltIn.Rules, r => r.Kind == RuleKinds.HtmlElement);
        Assert.Contains(BuiltIn.Rules, r => r.Kind == RuleKinds.TextPattern);
        Assert.Contains(BuiltIn.Rules, r => r.Kind == RuleKinds.ScriptLibrary);
        Assert.Contains(BuiltIn.Rules, r => r.Kind == RuleKinds.PackageVersion && r.Ecosystem == Ecosystems.Npm);
    }

    [Fact]
    public void Razor_view_upgrade_breaks_are_found_with_lines()
    {
        var view = """
            @using Microsoft.AspNetCore.Mvc.Versioning
            @Html.Partial("_Nav")
            @await Html.PartialAsync("_Footer")
            @Html.Action("Menu")
            @Styles.Render("~/Content/css")
            <environment names="Development"></environment>
            @Html.Raw(Model.Body)
            @* @Html.Partial("commented out") *@
            """;
        var matches = TextRuleEngine.Scan("Views/Home/Index.cshtml", view, BuiltIn.Rules, includeRazorUsings: true);

        Assert.Contains(matches, m => m.Rule.Id == "LEAP305" && m.Line == 1);   // @using moved namespace
        Assert.Contains(matches, m => m.Rule.Id == "LEAP504" && m.Line == 2);   // Html.Partial, not PartialAsync
        Assert.DoesNotContain(matches, m => m.Rule.Id == "LEAP504" && m.Line == 3);
        Assert.Contains(matches, m => m.Rule.Id == "LEAP502" && m.Line == 4);
        Assert.Contains(matches, m => m.Rule.Id == "LEAP503" && m.Line == 5);
        Assert.Contains(matches, m => m.Rule.Id == "LEAP505" && m.Line == 6);
        Assert.Contains(matches, m => m.Rule.Id == "LEAP605" && m.Line == 7);
        Assert.DoesNotContain(matches, m => m.Line == 8);                         // Razor comment ignored
    }

    [Fact]
    public void Blazor_components_are_not_mistaken_for_html_and_old_apis_are_found()
    {
        var ids = Ids("Pages/Index.razor", """
            @inject IUriHelper UriHelper
            <Center Title="component, not the obsolete <center> element" />
            <center>old html</center>
            """);
        Assert.Contains("LEAP510", ids);
        Assert.Single(ids, "LEAP520");
    }

    [Fact]
    public void Html_obsolete_markup_and_security_problems_are_found()
    {
        var html = """
            <meta http-equiv="X-UA-Compatible" content="IE=edge">
            <script src="https://code.jquery.com/jquery-1.12.4.min.js"></script>
            <script src="https://cdn.example.com/lib.js" integrity="sha384-abc" crossorigin="anonymous"></script>
            <script src="http://cdn.example.com/old.js"></script>
            <script>if (a<b) { document.write("<font>not a tag</font>"); }</script>
            <body bgcolor="#ffffff"><center>Hi</center><a href="javascript:void(0)">x</a>
            <!-- <marquee>commented out</marquee> -->
            """;
        var matches = TextRuleEngine.Scan("wwwroot/index.html", html, BuiltIn.Rules);

        Assert.Contains(matches, m => m.Rule.Id == "LEAP524" && m.Line == 1);
        Assert.Contains(matches, m => m.Rule.Id == "LEAP430" && m.Line == 2 && m.Detail == "jquery 1.12.4");
        Assert.Contains(matches, m => m.Rule.Id == "LEAP601" && m.Line == 2);     // no integrity
        Assert.DoesNotContain(matches, m => m.Rule.Id == "LEAP601" && m.Line == 3); // has integrity
        Assert.Contains(matches, m => m.Rule.Id == "LEAP603" && m.Line == 4);     // http script
        Assert.Contains(matches, m => m.Rule.Id == "LEAP612" && m.Line == 5);     // inline document.write
        Assert.Single(matches, m => m.Rule.Id == "LEAP520");                      // <center>, not the <font> inside the script string
        Assert.Contains(matches, m => m.Rule.Id == "LEAP523" && m.Line == 6);
        Assert.Contains(matches, m => m.Rule.Id == "LEAP604" && m.Line == 6);
        Assert.DoesNotContain(matches, m => m.Rule.Id == "LEAP522");             // inside an HTML comment
    }

    [Fact]
    public void Angularjs_page_and_cdn_version_are_flagged()
    {
        var ids = Ids("index.html", """
            <html ng-app="shop">
            <script src="https://ajax.googleapis.com/ajax/libs/angularjs/1.8.2/angular.min.js"></script>
            <div ng-bind-html-unsafe="html"></div>
            """);
        Assert.Contains("LEAP551", ids);
        Assert.Contains("LEAP550", ids);
        Assert.Contains("LEAP608", ids);
    }

    [Fact]
    public void Angular_and_react_code_upgrades_are_found()
    {
        var angular = Ids("src/app/app.module.ts", """
            import { Http } from '@angular/http';
            // import { HttpClientModule } from '@angular/common/http';  (comment: ignored)
            @NgModule({ entryComponents: [Dialog] })
            export class AppModule { constructor(r: Renderer, r2: Renderer2) {} }
            """);
        Assert.Contains("LEAP560", angular);
        Assert.Contains("LEAP563", angular);
        Assert.Single(angular, "LEAP562");          // Renderer, not Renderer2
        Assert.DoesNotContain("LEAP566", angular);  // only in a comment

        var react = Ids("src/index.jsx", """
            ReactDOM.render(<App />, document.getElementById("root"));
            class Old extends React.Component { componentWillMount() {} UNSAFE_componentWillMount() {} }
            const html = <div dangerouslySetInnerHTML={{ __html: body }} />;
            """);
        Assert.Contains("LEAP570", react);
        Assert.Single(react, "LEAP574");
        Assert.Contains("LEAP610", react);
    }

    [Fact]
    public void Css_and_sql_server_scripts_are_checked()
    {
        var css = Ids("styles/site.scss", """
            .x { filter: progid:DXImageTransform.Microsoft.gradient(); }
            :host ::ng-deep .mat-row { word-break: break-word; }
            /* .y { behavior: url(PIE.htc); } */
            """);
        Assert.Contains("LEAP530", css);
        Assert.Contains("LEAP533", css);
        Assert.Contains("LEAP534", css);
        Assert.DoesNotContain("LEAP532", css);     // commented out

        var sql = Ids("Database/Schema.sql", """
            CREATE TABLE Notes (Id int, Body ntext NULL, Photo image, Title nvarchar(100));
            SELECT * FROM Orders (NOLOCK);
            SELECT * FROM Orders WITH (NOLOCK);
            -- RAISERROR 50001 'commented out'
            RAISERROR 50001 'old syntax';
            EXEC(@sql);
            """);
        Assert.Equal(2, sql.Count(id => id == "LEAP701"));
        Assert.Single(sql, "LEAP706");
        Assert.Single(sql, "LEAP703");
        Assert.Contains("LEAP616", sql);
    }

    [Fact]
    public void Sql_built_by_concatenation_in_csharp_is_flagged()
    {
        var ids = Ids("Data/Repo.cs", """
            var a = new SqlCommand("SELECT * FROM T WHERE Id=" + id, cn);
            var b = new SqlCommand("SELECT * FROM T WHERE Id=@id", cn);
            """);
        Assert.Single(ids, "LEAP614");
    }

    [Fact]
    public void Npm_versions_use_the_lock_file_and_respect_ranges()
    {
        var packageJson = """
            { "dependencies": { "jquery": "^3.4.0", "angular": "1.8.2", "lodash": "^4.17.21" },
              "devDependencies": { "tslint": "6.1.3", "bootstrap": "4.6.0" } }
            """;
        var lockFile = """{ "packages": { "node_modules/jquery": { "version": "3.4.1" } } }""";
        var packages = NpmManifest.Read("ClientApp/package.json", packageJson, lockFile);
        var hits = PackageRules.Match(BuiltIn.PackageRules, packages).Select(h => h.Rule.Id).ToList();

        Assert.Contains("LEAP430", hits);          // jquery 3.4.1 from the lock file < 3.5.0
        Assert.Contains("LEAP420", hits);          // AngularJS end of life
        Assert.Contains("LEAP422", hits);          // tslint deprecated
        Assert.DoesNotContain("LEAP431", hits);    // lodash ^4.17.21 is fixed
        Assert.DoesNotContain("LEAP432", hits);    // bootstrap 4.6.0 is outside both vulnerable ranges
        Assert.Equal(2, packages.Single(p => p.Name == "tslint").Line);           // line shown in the report
    }

    [Fact]
    public void Versions_compare_loosely()
    {
        Assert.True(LooseVersion.TryParse("^3.4.1", out var a));
        Assert.True(LooseVersion.TryParse("v3.5", out var b));
        Assert.True(a.CompareTo(b) < 0);
        Assert.False(LooseVersion.TryParse("latest", out _));
        Assert.False(LooseVersion.TryParse("git+https://x", out _));
    }

    [Fact]
    public void Bad_team_patterns_are_skipped_with_a_warning()
    {
        var catalog = new RuleCatalog();
        catalog.AddFromJson("""
            { "schemaVersion": "1.1", "rules": [
              { "id": "T1", "kind": "text-pattern", "languages": ["css"], "pattern": "(unclosed", "message": "m" },
              { "id": "T2", "kind": "text-pattern", "languages": ["cobol"], "pattern": "x", "message": "m" },
              { "id": "T3", "kind": "script-library", "library": "knockout", "message": "no version" }
            ] }
            """, "team.rules.json");

        Assert.Empty(catalog.Rules);
        Assert.Contains(catalog.Warnings, w => w.Contains("T1") && w.Contains("invalid regular expression"));
        Assert.Contains(catalog.Warnings, w => w.Contains("T2") && w.Contains("unknown language"));
        Assert.Contains(catalog.Warnings, w => w.Contains("T3") && w.Contains("belowVersion"));
    }

    [Fact]
    public void Whole_solution_scan_covers_every_project_type_once()
    {
        var fs = new InMemoryFileSystem()
            .Add("/sln/Web/Web.csproj", """<Project Sdk="Microsoft.NET.Sdk.Web"><ItemGroup><PackageReference Include="Newtonsoft.Json" Version="12.0.3" /></ItemGroup></Project>""")
            .Add("/sln/Web/Views/Home/Index.cshtml", """@Html.Partial("_Nav")""")
            .Add("/sln/Web/ClientApp/client.esproj", "<Project />")
            .Add("/sln/Web/ClientApp/package.json", """{ "dependencies": { "react-scripts": "5.0.1" } }""")
            .Add("/sln/Web/ClientApp/src/index.js", "ReactDOM.render(<App />, root);")
            .Add("/sln/Web/ClientApp/node_modules/react-dom/index.js", "ReactDOM.render(x)")   // never scanned
            .Add("/sln/Db/Db.sqlproj", "<Project />")
            .Add("/sln/Db/dbo/Proc.sql", "SET ANSI_NULLS OFF")
            .Add("/sln/Legacy/Legacy.csproj", "<Project ToolsVersion=\"15.0\" />")
            .Add("/sln/Legacy/packages.config", """<packages><package id="jQuery" version="1.10.2" /></packages>""")
            .Add("/sln/Legacy/Default.aspx", """<%@ Page Language="C#" EnableViewStateMac="false" %>""");
        var scanner = new SolutionScanner(BuiltIn, new LeapConfig(), LeapServices.CreateDefault(files: fs));

        var findings = scanner.Scan("/sln");

        Assert.Equal(4, scanner.ProjectsScanned);
        Assert.Contains(findings, f => f.RuleId == "LEAP411" && f.Project == "Web");                  // Newtonsoft.Json 12
        Assert.Contains(findings, f => f.RuleId == "LEAP504" && f.Project == "Web");                  // Razor
        Assert.Contains(findings, f => f.RuleId == "LEAP426" && f.Project == "client");               // npm, owned by the .esproj
        Assert.Single(findings, f => f.RuleId == "LEAP570");                                         // node_modules skipped, no double scan
        Assert.Contains(findings, f => f.RuleId == "LEAP711" && f.Project == "Db");                   // SQL project
        Assert.Contains(findings, f => f.RuleId == "LEAP430" && f.Project == "Legacy");               // packages.config jQuery
        Assert.Contains(findings, f => f.RuleId == "LEAP511" && f.Project == "Legacy");               // Web Forms
        Assert.Contains(findings, f => f.RuleId == "LEAP607" && f.Project == "Legacy");
        Assert.Empty(scanner.Issues);
    }
}
