using System;
using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Leap.Analyzers
{
    /// <summary>
    /// Ctrl+. on LEAP305: replaces the old namespace with the new one. Supports "Fix all in solution".
    /// If anything goes wrong the document is returned unchanged: a quick fix must never damage code.
    /// </summary>
    [ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(NamespaceMovedCodeFix)), Shared]
    public sealed class NamespaceMovedCodeFix : CodeFixProvider
    {
        public override ImmutableArray<string> FixableDiagnosticIds => LeapAnalyzer.NamespaceFixableIds; // built-in namespace rules + team rules (LEAP900) that carry a "to"

        public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

        public override async Task RegisterCodeFixesAsync(CodeFixContext context)
        {
            SyntaxNode? root;
            try
            {
                root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (!(ex is OperationCanceledException))
            {
                return; // no fix offered; the diagnostic itself still explains the change
            }
            if (root == null) return;

            foreach (var diagnostic in context.Diagnostics)
            {
                if (!diagnostic.Properties.TryGetValue("to", out var to) || string.IsNullOrEmpty(to)) continue;
                var usingDirective = root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<UsingDirectiveSyntax>();
                if (usingDirective == null) continue;

                context.RegisterCodeFix(
                    CodeAction.Create(
                        title: "Leap: use namespace '" + to + "'",
                        createChangedDocument: ct => ReplaceAsync(context.Document, usingDirective, to!, ct),
                        equivalenceKey: "Leap.NamespaceMoved." + to),
                    diagnostic);
            }
        }

        private static async Task<Document> ReplaceAsync(Document document, UsingDirectiveSyntax usingDirective, string to, CancellationToken ct)
        {
            try
            {
                var root = await document.GetSyntaxRootAsync(ct).ConfigureAwait(false);
                if (root == null || usingDirective.Name == null) return document;

                var newName = SyntaxFactory.ParseName(to);
                if (newName.ContainsDiagnostics) return document; // invalid namespace in a rules file: change nothing

                var updated = usingDirective.WithName(newName.WithTriviaFrom(usingDirective.Name));
                return document.WithSyntaxRoot(root.ReplaceNode(usingDirective, updated));
            }
            catch (Exception ex) when (!(ex is OperationCanceledException))
            {
                return document; // never leave the file half-edited
            }
        }
    }
}
