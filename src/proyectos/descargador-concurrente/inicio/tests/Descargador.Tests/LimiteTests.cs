using Descargador;
using static ServidorFalso;

public class LimiteTests
{
    private static async Task<int> MaximoCon(int limite, int paginas)
    {
        var s = new ServidorFalso();
        var urls = Enumerable.Range(1, paginas).Select(i => $"https://a.pe/{i}").ToList();
        foreach (var u in urls) s.Responde(u, 60, Ok());
        await new Descargador.Descargador(s.Cliente(), maxSimultaneas: limite).BajarTodas(urls);
        return s.MaximoALaVez;
    }

    [Fact(DisplayName = "Nunca hay más de maxSimultaneas a la vez")]
    public async Task Respeta() => Assert.Equal(3, await MaximoCon(3, 12));

    [Fact(DisplayName = "Con límite 1 van de a una")]
    public async Task DeAUna() => Assert.Equal(1, await MaximoCon(1, 5));

    [Fact(DisplayName = "Todas terminan aunque haya límite")]
    public async Task Todas()
    {
        var s = new ServidorFalso();
        var urls = Enumerable.Range(1, 10).Select(i => $"https://a.pe/{i}").ToList();
        foreach (var u in urls) s.Responde(u, 20, Ok());
        var r = await new Descargador.Descargador(s.Cliente(), maxSimultaneas: 2).BajarTodas(urls);
        Assert.All(r, d => Assert.IsType<Pagina>(d.Value));
    }
}
