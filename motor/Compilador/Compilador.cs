using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

public static partial class Compilador
{
    static readonly List<MetadataReference> referencias = new();

    // Español de México: separador decimal "." (igual que en el código) y $ como moneda.
    static readonly System.Globalization.CultureInfo Cultura = new("es-MX");

    static Compilador()
    {
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = Cultura;
        System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = Cultura;
        System.Globalization.CultureInfo.CurrentCulture = Cultura;
        System.Globalization.CultureInfo.CurrentUICulture = Cultura;
    }

    /// <summary>Recibe una referencia de ensamblado (bytes de un .dll del ref pack).</summary>
    [JSExport]
    public static void AgregarReferencia(byte[] imagen) =>
        referencias.Add(MetadataReference.CreateFromImage(imagen));

    /// <summary>Compila el código del alumno, lo ejecuta y devuelve un JSON con el resultado.</summary>
    static readonly SyntaxTree usingsGlobales = CSharpSyntaxTree.ParseText("""
        global using System;
        global using System.Collections.Generic;
        global using System.IO;
        global using System.Linq;
        global using System.Net.Http;
        global using System.Threading;
        global using System.Threading.Tasks;
        """, new CSharpParseOptions(LanguageVersion.Preview));

    static CSharpCompilation Compilar(string codigo) =>
        CSharpCompilation.Create("Alumno",
            new[] { CSharpSyntaxTree.ParseText(codigo, new CSharpParseOptions(LanguageVersion.Preview), path: "Program.cs"), usingsGlobales },
            referencias,
            new CSharpCompilationOptions(OutputKind.ConsoleApplication,
                nullableContextOptions: NullableContextOptions.Enable,
                // Para las lecciones de punteros (en un proyecto: <AllowUnsafeBlocks>true</AllowUnsafeBlocks>).
                allowUnsafe: true,
                // WebAssembly tiene un solo hilo: compilar en paralelo bloquea y falla.
                concurrentBuild: false));

    static void Agregar(Resultado res, IEnumerable<Diagnostic> diagnosticos)
    {
        foreach (var d in diagnosticos.Where(d => d.Severity >= DiagnosticSeverity.Warning && d.Location.IsInSource
                                                  && d.Location.SourceTree?.FilePath == "Program.cs"))
        {
            var span = d.Location.GetLineSpan();
            res.Diagnosticos.Add(new Diagnostico(d.Id, d.Severity.ToString(), d.GetMessage(Cultura),
                span.StartLinePosition.Line + 1, span.StartLinePosition.Character + 1,
                span.EndLinePosition.Line + 1, span.EndLinePosition.Character + 1));
        }
    }

    /// <summary>Solo compila (sin emitir ni ejecutar): para subrayar errores mientras se escribe.</summary>
    [JSExport]
    public static string Diagnosticar(string codigo)
    {
        var res = new Resultado();
        var reloj = Stopwatch.StartNew();
        var diags = Compilar(codigo).GetDiagnostics();
        Agregar(res, diags);
        res.Compilo = !diags.Any(d => d.Severity == DiagnosticSeverity.Error);
        res.MsCompilacion = reloj.ElapsedMilliseconds;
        return Json(res);
    }

    [JSExport]
    public static async Task<string> Ejecutar(string codigo, string entrada)
    {
        var res = new Resultado();
        var reloj = Stopwatch.StartNew();
        var compilacion = Compilar(codigo);

        using var ms = new MemoryStream();
        var emitido = compilacion.Emit(ms);
        res.MsCompilacion = reloj.ElapsedMilliseconds;
        Agregar(res, emitido.Diagnostics);

        if (!emitido.Success)
        {
            res.Compilo = false;
            return Json(res);
        }
        res.Compilo = true;

        // Ejecutar capturando la consola.
        var salida = new StringWriter();
        var anterior = Console.Out;
        Console.SetOut(salida);
        // En el navegador Console.In no existe: el texto de entrada se inyecta con SetIn.
        try { Console.SetIn(new EcoLector(entrada ?? "", salida)); } catch (PlatformNotSupportedException) { }
        reloj.Restart();
        try
        {
            var ensamblado = Assembly.Load(ms.ToArray());
            var puntoEntrada = ensamblado.EntryPoint!;
            // Con await en las instrucciones de nivel superior, el compilador genera
            // <Main>$ que devuelve Task y un Main que lo bloquea. En WebAssembly
            // bloquear congela el único hilo, así que se espera la Task directamente.
            var asincrono = puntoEntrada.DeclaringType!
                .GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)
                .FirstOrDefault(m => m != puntoEntrada && typeof(Task).IsAssignableFrom(m.ReturnType)
                                     && m.GetParameters().Length == puntoEntrada.GetParameters().Length);
            var args = puntoEntrada.GetParameters().Length == 0 ? null : new object[] { Array.Empty<string>() };
            if (asincrono is not null)
                await (Task)asincrono.Invoke(null, args)!;
            else
                puntoEntrada.Invoke(null, args);
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            res.Excepcion = ex.InnerException.ToString();
        }
        catch (Exception ex)
        {
            res.Excepcion = ex.ToString();
        }
        finally
        {
            Console.SetOut(anterior);
        }
        res.MsEjecucion = reloj.ElapsedMilliseconds;
        res.Salida = salida.ToString();
        return Json(res);
    }

    static string Json(Resultado r) => JsonSerializer.Serialize(r, ContextoJson.Default.Resultado);
}

public record Diagnostico(string Id, string Severidad, string Mensaje, int Linea, int Columna, int LineaFin, int ColumnaFin);

public class Resultado
{
    public bool Compilo { get; set; }
    public List<Diagnostico> Diagnosticos { get; set; } = new();
    public string Salida { get; set; } = "";
    public string? Excepcion { get; set; }
    public long MsCompilacion { get; set; }
    public long MsEjecucion { get; set; }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(Resultado))]
partial class ContextoJson : JsonSerializerContext { }
