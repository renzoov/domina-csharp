using System.Diagnostics;
using LectorDeLogs;

if (args is ["generar", var destino, var cantidad])
{
    Generador.Escribir(destino, int.Parse(cantidad));
    Console.WriteLine($"Escribí {cantidad} líneas en {destino}");
    return 0;
}
if (args is not [var archivo])
{
    Console.WriteLine("Uso: LectorDeLogs generar <archivo> <líneas> | LectorDeLogs <archivo>");
    return 1;
}

// Tu versión y la ingenua, cada una con su tiempo y la memoria que pidió. Primero una vuelta de cada
// una sin mirar: la primera vez el JIT compila sin optimizar y el archivo todavía no está en memoria,
// y eso castiga a la que corre primero. (BenchmarkDotNet hace lo mismo, y con mucho más cuidado.)
Medir(() => { using var l = new StreamReader(archivo); return LectorDeLineas.Analizar(l); });
Medir(() => { using var l = new StreamReader(archivo); return Ingenuo.Analizar(l); });
var (e, sTuya, kbTuya) = Medir(() => { using var l = new StreamReader(archivo); return LectorDeLineas.Analizar(l); });
var (_, sIngenua, kbIngenua) = Medir(() => { using var l = new StreamReader(archivo); return Ingenuo.Analizar(l); });

Console.WriteLine($"{e.Lineas:N0} líneas · {e.Errores:N0} errores");
Console.WriteLine($"Tu versión:  {sTuya:0.00} s · pidió {kbTuya:N0} KB");
Console.WriteLine($"La ingenua:  {sIngenua:0.00} s · pidió {kbIngenua:N0} KB");
foreach (var (ruta, r) in e.PorRuta.OrderByDescending(kv => kv.Value.Pedidos))
    Console.WriteLine($"{ruta,-12} {r.Pedidos,9:N0} pedidos · {r.Promedio:0.0} ms de promedio");
return 0;

static (T Resultado, double Segundos, long KB) Medir<T>(Func<T> accion)
{
    long antes = GC.GetAllocatedBytesForCurrentThread();
    var reloj = Stopwatch.StartNew();
    var resultado = accion();
    return (resultado, reloj.Elapsed.TotalSeconds, (GC.GetAllocatedBytesForCurrentThread() - antes) / 1024);
}
