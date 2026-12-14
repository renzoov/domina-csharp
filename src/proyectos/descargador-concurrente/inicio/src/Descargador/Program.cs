using System.Diagnostics;
using Descargador;

if (args.Length == 0)
{
    Console.WriteLine("Uso: Descargador <url> [<url>…]");
    return 1;
}

// Ctrl+C cancela las descargas pendientes.
using var cancelar = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cancelar.Cancel(); };

using var http = new HttpClient();
var descargador = new Descargador.Descargador(http, maxSimultaneas: 4, reintentos: 2, tiempoMaximo: TimeSpan.FromSeconds(10));
var reloj = Stopwatch.StartNew();
foreach (var d in await descargador.BajarTodas(args, cancelar.Token))
{
    Console.WriteLine(d.Value switch
    {
        Pagina p => $"✓ {p.Url} · {p.Estado} · {p.Bytes} bytes",
        Fallo f => $"✗ {f.Url} · {f.Motivo}",
        _ => "",
    });
}
Console.WriteLine($"{args.Length} páginas en {reloj.Elapsed.TotalSeconds:0.0} s");
return 0;
