# Leap rules

Every rule in plain words. Click a code for what happened, what to do and how urgent it is.

| Code | What it is about | How urgent |
| --- | --- | --- |
| [LEAP301](LEAP301.md) | AddVersionedApiExplorer() was removed | Must fix before upgrading |
| [LEAP305](LEAP305.md) | Namespace moved: use 'Asp.Versioning' | Same behaviour, safe to apply |
| [LEAP320](LEAP320.md) | BinaryFormatter throws at runtime since .NET 9 | Works, but check the behaviour |
| [LEAP321](LEAP321.md) | WebRequest is obsolete (SYSLIB0014) | Works, but check the behaviour |
| [LEAP410](LEAP410.md) | Microsoft.AspNetCore.Mvc.Versioning is deprecated | Must fix before upgrading |
| [LEAP411](LEAP411.md) | Newtonsoft.Json below 13.0.1 can be crashed by deeply nested JSON (CVE-2024-21907) | Must fix before upgrading |
| [LEAP412](LEAP412.md) | WindowsAzure.Storage is deprecated and no longer gets fixes | Works, but check the behaviour |
| [LEAP420](LEAP420.md) | AngularJS (the 'angular' package) reached end of life in January 2022 and gets no security fixes | Must fix before upgrading |
| [LEAP421](LEAP421.md) | @angular/http was removed in Angular 8 | Must fix before upgrading |
| [LEAP422](LEAP422.md) | TSLint is deprecated and unmaintained | Works, but check the behaviour |
| [LEAP423](LEAP423.md) | Protractor reached end of life in 2023 | Works, but check the behaviour |
| [LEAP424](LEAP424.md) | node-sass (LibSass) is deprecated and lags behind Sass features | Depends on your code, check it |
| [LEAP425](LEAP425.md) | The 'request' package is deprecated and unmaintained | Works, but check the behaviour |
| [LEAP426](LEAP426.md) | Create React App (react-scripts) is deprecated | Works, but check the behaviour |
| [LEAP427](LEAP427.md) | Enzyme has no official adapter for React 18 or later | Works, but check the behaviour |
| [LEAP428](LEAP428.md) | @angular/flex-layout is deprecated and no longer published for new Angular versions | Works, but check the behaviour |
| [LEAP430](LEAP430.md) | jQuery below 3.5.0 has cross-site scripting flaws in its HTML handling (CVE-2020-11022, CVE-2020-11023) | Must fix before upgrading |
| [LEAP431](LEAP431.md) | lodash below 4.17.21 has a command injection flaw in template (CVE-2021-23337) | Must fix before upgrading |
| [LEAP432](LEAP432.md) | Bootstrap below 3.4.1 has a cross-site scripting flaw in tooltips and popovers (CVE-2019-8331) | Must fix before upgrading |
| [LEAP433](LEAP433.md) | moment below 2.29.4 has a regular expression denial-of-service flaw (CVE-2022-31129); moment is also in maintenance mode | Must fix before upgrading |
| [LEAP501](LEAP501.md) | @helper is not supported in ASP.NET Core Razor | Must fix before upgrading |
| [LEAP502](LEAP502.md) | Html.Action / Html.RenderAction do not exist in ASP.NET Core | Must fix before upgrading |
| [LEAP503](LEAP503.md) | Styles.Render / Scripts.Render (System.Web.Optimization) do not exist in ASP.NET Core | Must fix before upgrading |
| [LEAP504](LEAP504.md) | Html.Partial / Html.RenderPartial render synchronously and can deadlock in ASP.NET Core | Works, but check the behaviour |
| [LEAP505](LEAP505.md) | The 'names' attribute of the environment Tag Helper is obsolete | Same behaviour, safe to apply |
| [LEAP506](LEAP506.md) | Request.IsAjaxRequest() does not exist in ASP.NET Core | Must fix before upgrading |
| [LEAP510](LEAP510.md) | IUriHelper was renamed NavigationManager in Blazor | Must fix before upgrading |
| [LEAP511](LEAP511.md) | ASP.NET Web Forms pages do not run on .NET (Core); this page needs a migration plan to move off .NET Framework | Depends on your code, check it |
| [LEAP520](LEAP520.md) | Presentational HTML element is obsolete | Depends on your code, check it |
| [LEAP521](LEAP521.md) | Frames and applets are not supported in HTML5 or current browsers | Must fix before upgrading |
| [LEAP522](LEAP522.md) | <marquee> and <blink> are non-standard | Works, but check the behaviour |
| [LEAP523](LEAP523.md) | The bgcolor attribute is obsolete | Depends on your code, check it |
| [LEAP524](LEAP524.md) | X-UA-Compatible targets Internet Explorer, which is retired | Same behaviour, safe to apply |
| [LEAP530](LEAP530.md) | IE-only filter (progid / -ms-filter) has no effect in current browsers | Same behaviour, safe to apply |
| [LEAP531](LEAP531.md) | CSS expression() ran script in old Internet Explorer and is not supported anywhere now | Must fix before upgrading |
| [LEAP532](LEAP532.md) | CSS behavior: url(*.htc) only worked in old Internet Explorer | Same behaviour, safe to apply |
| [LEAP533](LEAP533.md) | Deep selectors (/deep/, >>>, ::ng-deep) are deprecated | Works, but check the behaviour |
| [LEAP534](LEAP534.md) | word-break: break-word is deprecated | Depends on your code, check it |
| [LEAP535](LEAP535.md) | The CSS clip property is deprecated | Depends on your code, check it |
| [LEAP540](LEAP540.md) | .live() was removed in jQuery 1.9 | Must fix before upgrading |
| [LEAP541](LEAP541.md) | jQuery.browser was removed in jQuery 1.9 | Must fix before upgrading |
| [LEAP542](LEAP542.md) | .size() was removed in jQuery 3.0 | Must fix before upgrading |
| [LEAP543](LEAP543.md) | .andSelf() was removed in jQuery 3.0 | Must fix before upgrading |
| [LEAP544](LEAP544.md) | .delegate() / .undelegate() / .unbind() are deprecated since jQuery 3.0 | Depends on your code, check it |
| [LEAP545](LEAP545.md) | jQuery.parseJSON is deprecated since jQuery 3.0 | Same behaviour, safe to apply |
| [LEAP546](LEAP546.md) | .success() / .error() callbacks were removed (jQuery 3.0 jqXHR, AngularJS 1.6 $http) | Must fix before upgrading |
| [LEAP550](LEAP550.md) | AngularJS 1.x reached end of life in January 2022 and gets no security fixes | Must fix before upgrading |
| [LEAP551](LEAP551.md) | This page bootstraps an AngularJS app (ng-app); AngularJS is end of life | Depends on your code, check it |
| [LEAP552](LEAP552.md) | AngularJS module code: AngularJS is end of life | Depends on your code, check it |
| [LEAP560](LEAP560.md) | @angular/http was removed in Angular 8 | Must fix before upgrading |
| [LEAP561](LEAP561.md) | ReflectiveInjector is deprecated (since Angular 5) and removed in later versions | Must fix before upgrading |
| [LEAP562](LEAP562.md) | Renderer was replaced by Renderer2 | Must fix before upgrading |
| [LEAP563](LEAP563.md) | entryComponents is no longer needed with Ivy (Angular 9+) | Same behaviour, safe to apply |
| [LEAP564](LEAP564.md) | ComponentFactoryResolver is deprecated (Angular 13+) | Depends on your code, check it |
| [LEAP565](LEAP565.md) | CanLoad is deprecated in favour of CanMatch | Depends on your code, check it |
| [LEAP566](LEAP566.md) | HttpClientModule is deprecated (Angular 18+) | Depends on your code, check it |
| [LEAP567](LEAP567.md) | TestBed.get() is deprecated since Angular 9 | Depends on your code, check it |
| [LEAP568](LEAP568.md) | The async() test helper was replaced by waitForAsync() | Must fix before upgrading |
| [LEAP570](LEAP570.md) | ReactDOM.render was removed in React 19 | Must fix before upgrading |
| [LEAP571](LEAP571.md) | ReactDOM.hydrate was removed in React 19 | Must fix before upgrading |
| [LEAP572](LEAP572.md) | unmountComponentAtNode was removed in React 19 | Must fix before upgrading |
| [LEAP573](LEAP573.md) | findDOMNode was removed in React 19 | Must fix before upgrading |
| [LEAP574](LEAP574.md) | Legacy lifecycle method (componentWillMount / componentWillReceiveProps / componentWillUpdate) is unsafe | Works, but check the behaviour |
| [LEAP575](LEAP575.md) | React.PropTypes was removed in React 16 | Must fix before upgrading |
| [LEAP576](LEAP576.md) | React 19 no longer checks propTypes | Depends on your code, check it |
| [LEAP577](LEAP577.md) | String refs were removed in React 19 | Must fix before upgrading |
| [LEAP578](LEAP578.md) | react-dom/test-utils was removed in React 19 (act moved to 'react') | Must fix before upgrading |
| [LEAP601](LEAP601.md) | External script without Subresource Integrity: a compromised CDN could run any code on your page | Depends on your code, check it |
| [LEAP602](LEAP602.md) | External stylesheet without Subresource Integrity | Depends on your code, check it |
| [LEAP603](LEAP603.md) | Script loaded over plain http: browsers block it on HTTPS pages (mixed content) and it can be tampered with | Must fix before upgrading |
| [LEAP604](LEAP604.md) | javascript: URL in a link: blocked by a Content Security Policy and a common XSS vector | Depends on your code, check it |
| [LEAP605](LEAP605.md) | Html.Raw writes HTML without encoding: if the value can contain user input, this is an XSS risk | Depends on your code, check it |
| [LEAP606](LEAP606.md) | Stylesheet imported over plain http | Must fix before upgrading |
| [LEAP607](LEAP607.md) | EnableViewStateMac="false" lets attackers tamper with ViewState (remote code execution risk) | Must fix before upgrading |
| [LEAP608](LEAP608.md) | ng-bind-html-unsafe was removed (AngularJS 1.2) because it allowed XSS | Must fix before upgrading |
| [LEAP609](LEAP609.md) | bypassSecurityTrust… turns off Angular's XSS protection for this value | Depends on your code, check it |
| [LEAP610](LEAP610.md) | dangerouslySetInnerHTML injects raw HTML: an XSS risk if the value can contain user input | Depends on your code, check it |
| [LEAP611](LEAP611.md) | eval() runs arbitrary code and is blocked by a strict Content Security Policy | Depends on your code, check it |
| [LEAP612](LEAP612.md) | document.write is discouraged: browsers may block it and it can wipe the page | Depends on your code, check it |
| [LEAP613](LEAP613.md) | Assigning innerHTML is an XSS sink if the value can contain user input | Depends on your code, check it |
| [LEAP614](LEAP614.md) | SQL command built from strings: SQL injection risk if any part comes from input | Depends on your code, check it |
| [LEAP615](LEAP615.md) | FromSqlRaw with an interpolated string does not parameterize: SQL injection risk | Must fix before upgrading |
| [LEAP616](LEAP616.md) | EXEC(@sql) runs dynamic SQL without parameters: SQL injection risk | Depends on your code, check it |
| [LEAP617](LEAP617.md) | xp_cmdshell runs operating-system commands from SQL Server | Must fix before upgrading |
| [LEAP701](LEAP701.md) | text / ntext / image data types are deprecated | Depends on your code, check it |
| [LEAP702](LEAP702.md) | Old outer join syntax (*= / =*) is not supported (compatibility level 90+) | Must fix before upgrading |
| [LEAP703](LEAP703.md) | RAISERROR without parentheses (RAISERROR 50001 'msg') was removed in SQL Server 2012 | Must fix before upgrading |
| [LEAP704](LEAP704.md) | SET ROWCOUNT is deprecated for INSERT, UPDATE and DELETE | Depends on your code, check it |
| [LEAP705](LEAP705.md) | COMPUTE / COMPUTE BY was removed in SQL Server 2012 | Must fix before upgrading |
| [LEAP706](LEAP706.md) | Table hint without WITH, e.g | Depends on your code, check it |
| [LEAP707](LEAP707.md) | Deprecated security / database procedure | Must fix before upgrading |
| [LEAP708](LEAP708.md) | DBCC DBREINDEX / INDEXDEFRAG / SHOWCONTIG are deprecated | Depends on your code, check it |
| [LEAP709](LEAP709.md) | GROUP BY ALL is deprecated | Depends on your code, check it |
| [LEAP710](LEAP710.md) | The FASTFIRSTROW hint was removed | Must fix before upgrading |
| [LEAP711](LEAP711.md) | SET ANSI_NULLS OFF is deprecated and will become an error | Works, but check the behaviour |
| [LEAP712](LEAP712.md) | The ::fn_ syntax for system functions is deprecated | Same behaviour, safe to apply |
