// Lee de la entrada estándar un JSON con los ejemplos [{ id, codigo, entrada }], compila y ejecuta
// cada uno como lo haría el motor del navegador, y escribe un JSON con su salida [{ id, salida }].
//
// La salida de un ejemplo es exactamente lo que verá el alumno al ejecutarlo:
//   - si compila: lo que escribió en la consola y, si terminó con una excepción, la línea
//     «Excepción no controlada: Tipo: mensaje»;
//   - si no compila: una línea por error, «(línea,columna): error CS####: mensaje».
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

var cultura = new CultureInfo("es-MX");
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = cultura;
CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = cultura;

// Las referencias del alumno, del mismo paquete que baja el navegador (herramientas/compilador.mjs):
// refs.json dice el nombre del paquete y el tamaño de cada ensamblado; el paquete es gzip.
var carpetaMotor = args[0];
using var indice = JsonDocument.Parse(File.ReadAllText(Path.Combine(carpetaMotor, "refs.json")));
var paquete = new MemoryStream();
using (var gz = new System.IO.Compression.GZipStream(File.OpenRead(Path.Combine(carpetaMotor, indice.RootElement.GetProperty("paquete").GetString()!)), System.IO.Compression.CompressionMode.Decompress))
    gz.CopyTo(paquete);
var bytes = paquete.ToArray();
var referencias = new List<MetadataReference>();
var pos = 0;
foreach (var r in indice.RootElement.GetProperty("refs").EnumerateArray())
{
    var largo = r.GetProperty("bytes").GetInt32();
    referencias.Add(MetadataReference.CreateFromImage(bytes.AsSpan(pos, largo).ToArray()));
    pos += largo;
}

var opcionesJson = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
// UTF-8 en los dos sentidos: en Windows la consola usa otra página de códigos y «¡» llegaría roto.
Console.InputEncoding = new UTF8Encoding(false);
Console.OutputEncoding = new UTF8Encoding(false);
var ejemplos = JsonSerializer.Deserialize<Ejemplo[]>(Console.In.ReadToEnd(), opcionesJson)!;
var parse = new CSharpParseOptions(LanguageVersion.Preview);
var globales = CSharpSyntaxTree.ParseText("""
    global using System;
    global using System.Collections.Generic;
    global using System.IO;
    global using System.Linq;
    global using System.Net.Http;
    global using System.Threading;
    global using System.Threading.Tasks;
    """, parse);

var consola = Console.Out;
var resultados = new List<Salida>();
foreach (var e in ejemplos)
{
    var compilacion = CSharpCompilation.Create("Alumno",
        [CSharpSyntaxTree.ParseText(e.Codigo, parse, path: "Program.cs"), globales], referencias,
        new CSharpCompilationOptions(OutputKind.ConsoleApplication, nullableContextOptions: NullableContextOptions.Enable, allowUnsafe: true));
    using var ms = new MemoryStream();
    var emitido = compilacion.Emit(ms);
    if (!emitido.Success)
    {
        var errores = emitido.Diagnostics
            .Where(d => d.Severity == DiagnosticSeverity.Error && d.Location.SourceTree?.FilePath == "Program.cs")
            .Select(d =>
            {
                var p = d.Location.GetLineSpan().StartLinePosition;
                return $"({p.Line + 1},{p.Character + 1}): error {d.Id}: {d.GetMessage(cultura)}";
            });
        resultados.Add(new Salida(e.Id, false, string.Join("\n", errores)));
        continue;
    }

    var texto = new StringWriter();
    Console.SetOut(texto);
    Console.SetIn(new EcoLector(e.Entrada ?? "", texto));
    var hilo = new Thread(() =>
    {
        try
        {
            var entrada = Assembly.Load(ms.ToArray()).EntryPoint!;
            var r = entrada.Invoke(null, entrada.GetParameters().Length == 0 ? null : [Array.Empty<string>()]);
            if (r is Task t) t.GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            var real = ex is TargetInvocationException { InnerException: { } i } ? i : ex;
            texto.WriteLine($"Excepción no controlada: {real.GetType().FullName}: {real.Message}");
        }
    });
    hilo.Start();
    if (!hilo.Join(TimeSpan.FromSeconds(8)))
    {
        Console.SetOut(consola);
        Console.Error.WriteLine($"El ejemplo {e.Id} tardó más de 8 s (¿bucle infinito?)");
        Environment.Exit(2);
    }
    Console.SetOut(consola);
    resultados.Add(new Salida(e.Id, true, texto.ToString().Replace("\r\n", "\n").TrimEnd()));
}
Console.Out.Write(JsonSerializer.Serialize(resultados, opcionesJson));

record Ejemplo(string Id, string Codigo, string? Entrada);
record Salida(string Id, bool Compilo, string Texto);
