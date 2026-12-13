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

    static readonly CSharpParseOptions Parseo = new(LanguageVersion.Preview);

    /// <summary>Los mismos «usings implícitos» que trae una aplicación de consola.</summary>
    static readonly SyntaxTree usingsGlobales = CSharpSyntaxTree.ParseText("""
        global using System;
        global using System.Collections.Generic;
        global using System.IO;
        global using System.Linq;
        global using System.Net.Http;
        global using System.Threading;
        global using System.Threading.Tasks;
        """, Parseo);

    /// <summary>Un archivo del alumno (los proyectos tienen varios; los ejemplos, solo Program.cs).</summary>
    public record Archivo(string Nombre, string Codigo);

    static CSharpCompilation Compilar(string codigo) => CompilarArchivos([new Archivo("Program.cs", codigo)]);

    /// <param name="principal">La clase con el Main, si no es la de las instrucciones de nivel superior.</param>
    static CSharpCompilation CompilarArchivos(IEnumerable<Archivo> archivos, string? principal = null) =>
        CSharpCompilation.Create("Alumno",
            archivos.Select(a => CSharpSyntaxTree.ParseText(a.Codigo, Parseo, path: a.Nombre)).Append(usingsGlobales),
            referencias,
            new CSharpCompilationOptions(OutputKind.ConsoleApplication,
                mainTypeName: principal,
                nullableContextOptions: NullableContextOptions.Enable,
                // Para las lecciones de punteros (en un proyecto: <AllowUnsafeBlocks>true</AllowUnsafeBlocks>).
                allowUnsafe: true,
                // WebAssembly tiene un solo hilo: compilar en paralelo bloquea y falla.
                concurrentBuild: false));

    static List<Archivo> LeerArchivos(string json) =>
        JsonSerializer.Deserialize(json, ContextoJson.Default.ListArchivo) ?? [];

    /// <summary>Errores y advertencias de los archivos del alumno (no los del propio motor, que empiezan con «(motor)»).</summary>
    static void Agregar(Resultado res, IEnumerable<Diagnostic> diagnosticos)
    {
        foreach (var d in diagnosticos)
        {
            if (d.Severity < DiagnosticSeverity.Warning || !d.Location.IsInSource) continue;
            var archivo = d.Location.SourceTree?.FilePath;
            if (string.IsNullOrEmpty(archivo) || archivo.StartsWith("(motor)")) continue;
            var span = d.Location.GetLineSpan();
            res.Diagnosticos.Add(new Diagnostico(d.Id, d.Severity.ToString(), d.GetMessage(Cultura),
                span.StartLinePosition.Line + 1, span.StartLinePosition.Character + 1,
                span.EndLinePosition.Line + 1, span.EndLinePosition.Character + 1, archivo));
        }
    }

    /// <summary>Solo compila (sin emitir ni ejecutar): para subrayar errores mientras se escribe.</summary>
    [JSExport]
    public static string Diagnosticar(string codigo) => Json(Diagnosticos(Compilar(codigo)));

    /// <summary>Como Diagnosticar, con todos los archivos de un proyecto.</summary>
    [JSExport]
    public static string DiagnosticarArchivos(string archivosJson) => Json(Diagnosticos(CompilarArchivos(LeerArchivos(archivosJson))));

    static Resultado Diagnosticos(CSharpCompilation compilacion)
    {
        var res = new Resultado();
        var reloj = Stopwatch.StartNew();
        var diags = compilacion.GetDiagnostics();
        Agregar(res, diags);
        res.Compilo = !diags.Any(d => d.Severity == DiagnosticSeverity.Error);
        res.MsCompilacion = reloj.ElapsedMilliseconds;
        return res;
    }

    [JSExport]
    public static async Task<string> Ejecutar(string codigo, string entrada) =>
        Json(await CompilarYEjecutar(Compilar(codigo), entrada));

    /// <summary>Ejecuta un proyecto de varios archivos (su Program.cs).</summary>
    [JSExport]
    public static async Task<string> EjecutarArchivos(string archivosJson, string entrada) =>
        Json(await CompilarYEjecutar(CompilarArchivos(LeerArchivos(archivosJson)), entrada, cortarAlAgotar: true));

    /// <param name="cortarAlAgotar">Los proyectos son interactivos (un juego que pregunta y pregunta): cuando se acaban las
    /// líneas de la caja de la consola, el programa se detiene en vez de recibir null para siempre.</param>
    static async Task<Resultado> CompilarYEjecutar(CSharpCompilation compilacion, string entrada, bool cortarAlAgotar = false)
    {
        var res = new Resultado();
        var reloj = Stopwatch.StartNew();
        using var ms = new MemoryStream();
        var emitido = compilacion.Emit(ms);
        res.MsCompilacion = reloj.ElapsedMilliseconds;
        Agregar(res, emitido.Diagnostics);
        if (!emitido.Success) return res;
        res.Compilo = true;

        // Ejecutar capturando la consola.
        var salida = new StringWriter();
        reloj.Restart();
        (_, res.Excepcion) = await EjecutarEnsamblado(ms.ToArray(), entrada, salida, cortarAlAgotar);
        res.MsEjecucion = reloj.ElapsedMilliseconds;
        res.Salida = salida.ToString();
        if (res.Excepcion == EntradaAgotada.Marca)
        {
            res.Excepcion = null;
            res.EntradaAgotada = true;
        }
        return res;
    }

    /// <summary>Carga el ensamblado y corre su punto de entrada con la consola redirigida.</summary>
    static async Task<(Assembly? ensamblado, string? excepcion)> EjecutarEnsamblado(byte[] imagen, string entrada, StringWriter salida, bool cortarAlAgotar = false)
    {
        var anterior = Console.Out;
        Console.SetOut(salida);
        // En el navegador Console.In no existe: el texto de entrada se inyecta con SetIn.
        try { Console.SetIn(cortarAlAgotar ? new LectorQueCorta(entrada ?? "", salida) : new EcoLector(entrada ?? "", salida)); } catch (PlatformNotSupportedException) { }
        Assembly? ensamblado = null;
        try
        {
            ensamblado = Assembly.Load(imagen);
            var puntoEntrada = ensamblado.EntryPoint!;
            // Con await en las instrucciones de nivel superior, el compilador genera
            // <Main>$ que devuelve Task y un Main que lo bloquea. En WebAssembly
            // bloquear congela el único hilo, así que se espera la Task directamente.
            var asincrono = puntoEntrada.ReturnType == typeof(Task) || puntoEntrada.ReturnType == typeof(Task<int>)
                ? puntoEntrada
                : puntoEntrada.DeclaringType!
                    .GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)
                    .FirstOrDefault(m => m != puntoEntrada && typeof(Task).IsAssignableFrom(m.ReturnType)
                                         && m.GetParameters().Length == puntoEntrada.GetParameters().Length);
            var args = puntoEntrada.GetParameters().Length == 0 ? null : new object[] { Array.Empty<string>() };
            if (asincrono is not null)
                await (Task)asincrono.Invoke(null, args)!;
            else
                puntoEntrada.Invoke(null, args);
            return (ensamblado, null);
        }
        catch (TargetInvocationException ex) when (ex.InnerException is EntradaAgotada)
        {
            return (ensamblado, EntradaAgotada.Marca);
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            return (ensamblado, ex.InnerException.ToString());
        }
        catch (EntradaAgotada)
        {
            return (ensamblado, EntradaAgotada.Marca);
        }
        catch (Exception ex)
        {
            return (ensamblado, ex.ToString());
        }
        finally
        {
            Console.SetOut(anterior);
        }
    }

    static string Json(Resultado r) => JsonSerializer.Serialize(r, ContextoJson.Default.Resultado);
}

public record Diagnostico(string Id, string Severidad, string Mensaje, int Linea, int Columna, int LineaFin, int ColumnaFin, string? Archivo = null);

public class Resultado
{
    public bool Compilo { get; set; }
    public List<Diagnostico> Diagnosticos { get; set; } = new();
    public string Salida { get; set; } = "";
    public string? Excepcion { get; set; }
    public long MsCompilacion { get; set; }
    public long MsEjecucion { get; set; }
    /// <summary>El programa pidió otra línea y la caja de la consola ya no tenía (solo en proyectos).</summary>
    public bool EntradaAgotada { get; set; }
}

/// <summary>Se lanza dentro del programa del alumno cuando pide una línea que no hay; el motor la atrapa.</summary>
sealed class EntradaAgotada() : Exception("Se acabaron las líneas de la caja de la consola.")
{
    public const string Marca = "(entrada agotada)";
}

/// <summary>
/// Como EcoLector: al terminarse el texto devuelve null una vez, como una consola de verdad (así termina
/// un <c>while (Console.ReadLine() is { } linea)</c>). Si el programa vuelve a pedir, lo detiene: es un
/// bucle que no sabe terminar y, en un solo hilo, colgaría la página.
/// </summary>
sealed class LectorQueCorta(string texto, TextWriter eco) : TextReader
{
    private readonly EcoLector lector = new(texto, eco);
    private bool avisado;

    public override string? ReadLine() => lector.ReadLine() ?? Fin<string?>(null);
    public override int Read() { var c = lector.Read(); return c >= 0 ? c : Fin(-1); }
    public override int Peek() => lector.Peek();

    private T Fin<T>(T valor)
    {
        if (avisado) throw new EntradaAgotada();
        avisado = true;
        return valor;
    }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(Resultado))]
[JsonSerializable(typeof(List<Compilador.Archivo>))]
[JsonSerializable(typeof(ResultadoPruebas))]
partial class ContextoJson : JsonSerializerContext { }
