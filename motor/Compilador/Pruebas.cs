using System.Reflection;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;
using Microsoft.CodeAnalysis;

// Pruebas de los proyectos del navegador. Cada paso de un proyecto trae un archivo de pruebas
// (Paso1.cs, Paso2.cs…) con una clase estática del mismo nombre y métodos marcados con [Prueba].
// El motor los compila junto con los archivos del alumno (sin su Program.cs, que es solo para
// probar a mano) y con FuentePruebas: un mini Assert parecido al de xUnit y el ejecutor.
public static partial class Compilador
{
    const string ArchivoPruebas = "(motor)/Pruebas.cs";

    /// <summary>Compila los archivos con las pruebas y las corre. Devuelve un JSON con el resultado de cada una.</summary>
    [JSExport]
    public static async Task<string> Probar(string archivosJson)
    {
        var res = new ResultadoPruebas();
        var compilacion = CompilarArchivos(LeerArchivos(archivosJson).Append(new Archivo(ArchivoPruebas, FuentePruebas)), "EjecutorDePruebas");
        using var ms = new MemoryStream();
        var emitido = compilacion.Emit(ms);
        var r = new Resultado();
        Agregar(r, emitido.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error));
        res.Diagnosticos = r.Diagnosticos;
        if (!emitido.Success) return JsonSerializer.Serialize(res, ContextoJson.Default.ResultadoPruebas);
        res.Compilo = true;

        // Lo que el código del alumno escriba en la consola durante las pruebas no importa.
        var (ensamblado, excepcion) = await EjecutarEnsamblado(ms.ToArray(), "", new StringWriter());
        res.Excepcion = excepcion;
        if (ensamblado?.GetType("EjecutorDePruebas")?.GetField("Resultados")?.GetValue(null) is System.Collections.IEnumerable lista)
            foreach (var x in lista)
            {
                var t = x.GetType();
                string? Campo(string n) => t.GetField(n)?.GetValue(x)?.ToString();
                res.Pruebas.Add(new ResultadoPrueba(Campo("Paso") ?? "", Campo("Nombre") ?? "", Campo("Ok") == "True", Campo("Mensaje")));
            }
        return JsonSerializer.Serialize(res, ContextoJson.Default.ResultadoPruebas);
    }

    // Lo que ve el autor de las pruebas. Mensajes en español y pensados para el alumno: «se esperaba X y dio Y».
    const string FuentePruebas = """
        using System.Globalization;
        using System.Reflection;

        /// <summary>Marca un método estático de una clase PasoN como prueba. La descripción es lo que ve el alumno.</summary>
        [AttributeUsage(AttributeTargets.Method)]
        public sealed class PruebaAttribute(string descripcion) : Attribute
        {
            public string Descripcion { get; } = descripcion;
        }

        public sealed class FalloDePrueba(string mensaje) : Exception(mensaje);

        public static class Afirmar
        {
            public static void Igual<T>(T esperado, T real, string? que = null)
            {
                if (!EqualityComparer<T>.Default.Equals(esperado, real))
                    throw new FalloDePrueba($"{Que(que)}se esperaba {Mostrar(esperado)} y dio {Mostrar(real)}");
            }

            public static void Distinto<T>(T noEsperado, T real, string? que = null)
            {
                if (EqualityComparer<T>.Default.Equals(noEsperado, real))
                    throw new FalloDePrueba($"{Que(que)}no debía dar {Mostrar(real)}");
            }

            public static void Verdadero(bool condicion, string mensaje)
            {
                if (!condicion) throw new FalloDePrueba(mensaje);
            }

            public static void Falso(bool condicion, string mensaje) => Verdadero(!condicion, mensaje);

            public static void Nulo(object? valor, string? que = null)
            {
                if (valor is not null) throw new FalloDePrueba($"{Que(que)}se esperaba null y dio {Mostrar(valor)}");
            }

            public static void NoNulo(object? valor, string? que = null)
            {
                if (valor is null) throw new FalloDePrueba($"{Que(que)}dio null");
            }

            public static void Cerca(double esperado, double real, double tolerancia, string? que = null)
            {
                if (Math.Abs(esperado - real) > tolerancia)
                    throw new FalloDePrueba($"{Que(que)}se esperaba {Mostrar(esperado)} (±{Mostrar(tolerancia)}) y dio {Mostrar(real)}");
            }

            public static void Contiene(string esperado, string? texto, string? que = null)
            {
                if (texto is null || !texto.Contains(esperado))
                    throw new FalloDePrueba($"{Que(que)}se esperaba que contuviera {Mostrar(esperado)} y dio {Mostrar(texto)}");
            }

            public static void SecuenciaIgual<T>(IEnumerable<T> esperado, IEnumerable<T>? real, string? que = null)
            {
                if (real is null || !esperado.SequenceEqual(real))
                    throw new FalloDePrueba($"{Que(que)}se esperaba {Mostrar(esperado)} y dio {Mostrar(real)}");
            }

            public static TEx Lanza<TEx>(Action accion, string? que = null) where TEx : Exception
            {
                try { accion(); }
                catch (TEx ex) { return ex; }
                catch (Exception ex) { throw new FalloDePrueba($"{Que(que)}se esperaba {typeof(TEx).Name} y lanzó {ex.GetType().Name}: {ex.Message}"); }
                throw new FalloDePrueba($"{Que(que)}se esperaba que lanzara {typeof(TEx).Name} y no lanzó nada");
            }

            static string Que(string? que) => que is null ? "" : $"{que}: ";

            public static string Mostrar(object? v) => v switch
            {
                null => "null",
                string s => $"\"{s}\"",
                char c => $"'{c}'",
                bool b => b ? "true" : "false",
                IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
                System.Collections.IEnumerable e => "[" + string.Join(", ", e.Cast<object?>().Select(Mostrar)) + "]",
                _ => v.ToString() ?? "",
            };
        }

        public sealed class ResultadoDePrueba
        {
            public string Paso = "";
            public string Nombre = "";
            public bool Ok;
            public string? Mensaje;
        }

        /// <summary>Corre las pruebas de cada clase PasoN, en orden de paso y en el orden en que están escritas.</summary>
        public static class EjecutorDePruebas
        {
            public static List<ResultadoDePrueba> Resultados = new();

            public static async Task Main()
            {
                var pasos = typeof(EjecutorDePruebas).Assembly.GetTypes()
                    .Where(t => t.Name.StartsWith("Paso") && int.TryParse(t.Name[4..], out _))
                    .OrderBy(t => int.Parse(t.Name[4..]));
                foreach (var tipo in pasos)
                    foreach (var m in tipo.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
                                 .Where(m => m.GetCustomAttribute<PruebaAttribute>() is not null)
                                 .OrderBy(m => m.MetadataToken))
                    {
                        var r = new ResultadoDePrueba { Paso = tipo.Name, Nombre = m.GetCustomAttribute<PruebaAttribute>()!.Descripcion };
                        try
                        {
                            if (m.Invoke(null, null) is Task t) await t;
                            r.Ok = true;
                        }
                        catch (Exception ex)
                        {
                            var e = ex is TargetInvocationException { InnerException: { } i } ? i : ex;
                            r.Mensaje = e switch
                            {
                                FalloDePrueba f => f.Message,
                                NotImplementedException => "todavía no está hecho (lanza NotImplementedException)",
                                _ => $"lanzó {e.GetType().Name}: {e.Message}",
                            };
                        }
                        Resultados.Add(r);
                    }
            }
        }
        """;
}

public record ResultadoPrueba(string Paso, string Nombre, bool Ok, string? Mensaje);

public class ResultadoPruebas
{
    public bool Compilo { get; set; }
    public List<Diagnostico> Diagnosticos { get; set; } = new();
    public List<ResultadoPrueba> Pruebas { get; set; } = new();
    /// <summary>Si las pruebas no llegaron a terminar (algo falló fuera de una prueba).</summary>
    public string? Excepcion { get; set; }
}
