using System.Diagnostics;
using Descargador;
using static ServidorFalso;

public class TiempoTests
{
    [Fact(DisplayName = "Una página lenta da «Tiempo agotado» sin esperarla")]
    public async Task Agotado()
    {
        var s = new ServidorFalso().Responde("https://a.pe/lenta", 5000, Ok());
        var reloj = Stopwatch.StartNew();
        var d = await new Descargador.Descargador(s.Cliente(), reintentos: 0, tiempoMaximo: TimeSpan.FromMilliseconds(150)).BajarUna("https://a.pe/lenta");
        Assert.Equal(new Fallo("https://a.pe/lenta", "Tiempo agotado"), d.Value);
        Assert.True(reloj.ElapsedMilliseconds < 2000, $"tardó {reloj.ElapsedMilliseconds} ms");
    }

    [Fact(DisplayName = "El tiempo máximo es por página")]
    public async Task PorPagina()
    {
        var s = new ServidorFalso().Responde("https://a.pe/lenta", 5000, Ok()).Responde("https://a.pe/rapida", 20, Ok());
        var r = await new Descargador.Descargador(s.Cliente(), reintentos: 0, tiempoMaximo: TimeSpan.FromMilliseconds(300))
            .BajarTodas(["https://a.pe/lenta", "https://a.pe/rapida"]);
        Assert.IsType<Fallo>(r[0].Value);
        Assert.IsType<Pagina>(r[1].Value);
    }

    [Fact(DisplayName = "Cancelar detiene todo y lanza OperationCanceledException")]
    public async Task Cancelar()
    {
        var s = new ServidorFalso();
        var urls = Enumerable.Range(1, 6).Select(i => $"https://a.pe/{i}").ToList();
        foreach (var u in urls) s.Responde(u, 5000, Ok());
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(150));
        var reloj = Stopwatch.StartNew();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new Descargador.Descargador(s.Cliente()).BajarTodas(urls, cts.Token));
        Assert.True(reloj.ElapsedMilliseconds < 2000, $"tardó {reloj.ElapsedMilliseconds} ms en detenerse");
    }
}
