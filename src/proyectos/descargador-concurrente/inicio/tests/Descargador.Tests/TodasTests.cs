using System.Diagnostics;
using Descargador;
using static ServidorFalso;

public class TodasTests
{
    [Fact(DisplayName = "Devuelve los resultados en el orden de las urls")]
    public async Task Orden()
    {
        var s = new ServidorFalso().Responde("https://a.pe/1", 200, Ok(1)).Responde("https://a.pe/2", 10, Ok(2)).Responde("https://a.pe/3", 100, Ok(3));
        var r = await new Descargador.Descargador(s.Cliente()).BajarTodas(["https://a.pe/1", "https://a.pe/2", "https://a.pe/3"]);
        Assert.Equal([1, 2, 3], r.Select(d => ((Pagina)d.Value!).Bytes));
    }

    [Fact(DisplayName = "Las baja al mismo tiempo, no una detrás de otra")]
    public async Task ALaVez()
    {
        var s = new ServidorFalso();
        var urls = Enumerable.Range(1, 8).Select(i => $"https://a.pe/{i}").ToList();
        foreach (var u in urls) s.Responde(u, 250, Ok());
        var reloj = Stopwatch.StartNew();
        await new Descargador.Descargador(s.Cliente()).BajarTodas(urls);
        Assert.True(reloj.ElapsedMilliseconds < 1200, $"tardó {reloj.ElapsedMilliseconds} ms: una detrás de otra serían 2000");
    }

    [Fact(DisplayName = "Un fallo no detiene a las demás")]
    public async Task UnFallo()
    {
        var s = new ServidorFalso().Responde("https://a.pe/1", 0, Ok());
        var r = await new Descargador.Descargador(s.Cliente()).BajarTodas(["https://a.pe/1", "https://a.pe/no"]);
        Assert.IsType<Pagina>(r[0].Value);
        Assert.IsType<Fallo>(r[1].Value);
    }
}
