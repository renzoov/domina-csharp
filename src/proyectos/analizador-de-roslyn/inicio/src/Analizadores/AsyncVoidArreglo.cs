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

    // Tareas 4 y 5: ofrece el arreglo para los métodos y las funciones locales (no para las lambdas).
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        // TODO
        await Task.CompletedTask;
    }
}
