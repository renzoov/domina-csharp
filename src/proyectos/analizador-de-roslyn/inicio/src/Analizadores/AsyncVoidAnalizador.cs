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

    // Los dos mensajes de la regla: {0} es el nombre del método.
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

        // TODO (tarea 1): registra una acción para los MethodDeclaration.
        // TODO (tarea 3): y para las funciones locales y las lambdas.
    }

    // Tarea 2: ¿es un manejador de eventos? (object sender, algo que hereda de EventArgs)
    private static bool EsManejadorDeEventos(IMethodSymbol metodo, Compilation compilacion)
    {
        // TODO
        return false;
    }
}
