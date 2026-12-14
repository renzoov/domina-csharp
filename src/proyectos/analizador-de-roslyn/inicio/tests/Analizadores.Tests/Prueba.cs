using System.Collections.Immutable;
using Analizadores;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

// Lo que hace el compilador con tu analizador, en chico: compila el código, corre la regla
// y, si se pide, aplica el arreglo como lo haría el editor con Ctrl+.
static class Prueba
{
    private static readonly ImmutableArray<MetadataReference> Referencias =
    [
        .. ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
            .Select(ruta => (MetadataReference)MetadataReference.CreateFromFile(ruta)),
    ];

    private static readonly CSharpCompilationOptions Opciones = new(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable);

    // Los avisos de tu analizador, ordenados por posición. Si el código de la prueba no compila, falla.
    public static async Task<ImmutableArray<Diagnostic>> Avisos(string codigo)
    {
        var arbol = CSharpSyntaxTree.ParseText(codigo, new CSharpParseOptions(LanguageVersion.Preview));
        var compilacion = CSharpCompilation.Create("Prueba", [arbol], Referencias, Opciones);
        var errores = compilacion.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToList();
        Assert.True(errores.Count == 0, "el código de la prueba no compila: " + string.Join("; ", errores));
        var avisos = await compilacion.WithAnalyzers([new AsyncVoidAnalizador()]).GetAnalyzerDiagnosticsAsync();
        return [.. avisos.OrderBy(a => a.Location.SourceSpan.Start)];
    }

    // El texto que marca el aviso (lo que queda subrayado).
    public static string Subrayado(Diagnostic aviso) => aviso.Location.SourceTree!.GetText().ToString(aviso.Location.SourceSpan);

    // Los arreglos que ofrece tu CodeFixProvider para el primer aviso.
    public static async Task<(Document Documento, List<CodeAction> Acciones)> Arreglos(string codigo, int aviso = 0)
    {
        var espacio = new AdhocWorkspace();
        var proyecto = espacio.AddProject("Prueba", LanguageNames.CSharp)
            .WithMetadataReferences(Referencias)
            .WithCompilationOptions(Opciones)
            .WithParseOptions(new CSharpParseOptions(LanguageVersion.Preview));
        var documento = proyecto.AddDocument("Prueba.cs", SourceText.From(codigo));
        var avisos = await Avisos(codigo);
        Assert.True(avisos.Length > aviso, $"el analizador dio {avisos.Length} avisos y la prueba necesita el número {aviso + 1}");

        // El aviso, pero sobre el árbol del documento (es otra compilación).
        var arbol = (await documento.GetSyntaxTreeAsync())!;
        var diagnostico = Diagnostic.Create(avisos[aviso].Descriptor, Location.Create(arbol, avisos[aviso].Location.SourceSpan));
        var acciones = new List<CodeAction>();
        var contexto = new CodeFixContext(documento, diagnostico, (accion, _) => acciones.Add(accion), CancellationToken.None);
        await new AsyncVoidArreglo().RegisterCodeFixesAsync(contexto);
        return (documento, acciones);
    }

    // Aplica el primer arreglo y devuelve el código que queda.
    public static async Task<string> Arreglar(string codigo, int aviso = 0)
    {
        var (documento, acciones) = await Arreglos(codigo, aviso);
        Assert.True(acciones.Count > 0, "tu CodeFixProvider no ofreció ningún arreglo");
        var operaciones = await acciones[0].GetOperationsAsync(CancellationToken.None);
        var solucion = operaciones.OfType<ApplyChangesOperation>().Single().ChangedSolution;
        return (await solucion.GetDocument(documento.Id)!.GetTextAsync()).ToString();
    }

    // Normaliza los saltos de línea para comparar.
    public static string Lf(string texto) => texto.Replace("\r\n", "\n");
}
