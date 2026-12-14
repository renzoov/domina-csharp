using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Analizadores;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class AsyncVoidAnalizador : DiagnosticAnalyzer
{
    public const string Id = "DCS001";

    public static readonly DiagnosticDescriptor Regla = new(
        Id,
        title: "Evita async void",
        messageFormat: "'{0}' es async void: nadie puede esperarlo ni atrapar sus excepciones. Usa async Task.",
        category: "Uso",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor ReglaLambda = new(
        Id,
        title: "Evita async void",
        messageFormat: "Esta lambda async se convierte en un delegado que devuelve void: nadie puede esperarla ni atrapar sus excepciones",
        category: "Uso",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Regla, ReglaLambda];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(AnalizarMetodo, SyntaxKind.MethodDeclaration, SyntaxKind.LocalFunctionStatement);
        context.RegisterSyntaxNodeAction(AnalizarLambda, SyntaxKind.ParenthesizedLambdaExpression, SyntaxKind.SimpleLambdaExpression, SyntaxKind.AnonymousMethodExpression);
    }

    private static void AnalizarMetodo(SyntaxNodeAnalysisContext ctx)
    {
        var (modificadores, tipo, nombre) = ctx.Node switch
        {
            MethodDeclarationSyntax m => (m.Modifiers, m.ReturnType, m.Identifier),
            LocalFunctionStatementSyntax f => (f.Modifiers, f.ReturnType, f.Identifier),
            _ => default,
        };
        if (!modificadores.Any(SyntaxKind.AsyncKeyword)) return;
        if (tipo is not PredefinedTypeSyntax { Keyword.RawKind: (int)SyntaxKind.VoidKeyword }) return;
        if (ctx.SemanticModel.GetDeclaredSymbol(ctx.Node, ctx.CancellationToken) is IMethodSymbol metodo && EsManejadorDeEventos(metodo, ctx.Compilation)) return;

        ctx.ReportDiagnostic(Diagnostic.Create(Regla, tipo.GetLocation(), nombre.ValueText));
    }

    private static void AnalizarLambda(SyntaxNodeAnalysisContext ctx)
    {
        var funcion = (AnonymousFunctionExpressionSyntax)ctx.Node;
        if (!funcion.AsyncKeyword.IsKind(SyntaxKind.AsyncKeyword)) return;
        // El tipo de una lambda lo decide a qué delegado se convierte: Action → void, Func<Task> → Task.
        if (ctx.SemanticModel.GetSymbolInfo(funcion, ctx.CancellationToken).Symbol is IMethodSymbol { ReturnsVoid: true })
            ctx.ReportDiagnostic(Diagnostic.Create(ReglaLambda, funcion.GetLocation()));
    }

    private static bool EsManejadorDeEventos(IMethodSymbol metodo, Compilation compilacion)
    {
        if (metodo.Parameters.Length != 2) return false;
        var eventArgs = compilacion.GetTypeByMetadataName("System.EventArgs");
        if (metodo.Parameters[0].Type.SpecialType != SpecialType.System_Object || eventArgs is null) return false;
        for (var t = metodo.Parameters[1].Type; t is not null; t = t.BaseType)
            if (SymbolEqualityComparer.Default.Equals(t, eventArgs)) return true;
        return false;
    }
}
