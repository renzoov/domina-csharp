using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Analizadores;

[ExportCodeFixProvider(LanguageNames.CSharp), Shared]
public sealed class AsyncVoidArreglo : CodeFixProvider
{
    public const string Titulo = "Cambiar a async Task";

    public override ImmutableArray<string> FixableDiagnosticIds => [AsyncVoidAnalizador.Id];

    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var raiz = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        // El aviso marca el «void»; si marca una lambda, no es un PredefinedType y no hay arreglo.
        if (raiz?.FindNode(context.Span, getInnermostNodeForTie: true) is not PredefinedTypeSyntax tipoVoid) return;

        context.RegisterCodeFix(
            CodeAction.Create(Titulo, ct => CambiarATask(context.Document, raiz, tipoVoid, ct), equivalenceKey: Titulo),
            context.Diagnostics);
    }

    private static Task<Document> CambiarATask(Document documento, SyntaxNode raiz, PredefinedTypeSyntax tipoVoid, CancellationToken ct)
    {
        // «Task» con los mismos espacios y comentarios que tenía «void».
        var task = SyntaxFactory.IdentifierName("Task").WithTriviaFrom(tipoVoid);
        var nueva = raiz.ReplaceNode(tipoVoid, task);

        if (nueva is CompilationUnitSyntax unidad && !unidad.Usings.Any(u => u.Name?.ToString() == "System.Threading.Tasks"))
        {
            // SyntaxFactory arma los nodos sin espacios: NormalizeWhitespace los pone.
            var usingTasks = SyntaxFactory.UsingDirective(SyntaxFactory.ParseName("System.Threading.Tasks"))
                .NormalizeWhitespace()
                .WithTrailingTrivia(SyntaxFactory.ElasticCarriageReturnLineFeed);
            nueva = unidad.WithUsings(unidad.Usings.Insert(0, usingTasks));
        }
        return Task.FromResult(documento.WithSyntaxRoot(nueva));
    }
}
