using Descargador;
using static ServidorFalso;

public class ReintentosTests
{
    private static Descargador.Descargador Con(ServidorFalso s, int reintentos) =>
        new(s.Cliente(), reintentos: reintentos) { EsperaInicial = TimeSpan.FromMilliseconds(5) };

    [Fact(DisplayName = "Reintenta un 503 hasta que responde")]
    public async Task Reintenta()
    {
        var s = new ServidorFalso().Responde("https://a.pe/", 0, Codigo(503), Codigo(503), Ok(7));
        var d = await Con(s, 2).BajarUna("https://a.pe/");
        Assert.Equal(new Pagina("https://a.pe/", 200, 7), d.Value);
        Assert.Equal(3, s.Pedidos("https://a.pe/"));
    }

    [Fact(DisplayName = "Si se acaban los reintentos, devuelve el último fallo")]
    public async Task SeAcaban()
    {
        var s = new ServidorFalso().Responde("https://a.pe/", 0, Codigo(503), Codigo(503), Ok());
        Assert.Equal(new Fallo("https://a.pe/", "HTTP 503"), (await Con(s, 1).BajarUna("https://a.pe/")).Value);
        Assert.Equal(2, s.Pedidos("https://a.pe/"));
    }

    [Fact(DisplayName = "Un 404 no se reintenta")]
    public async Task NoReintenta()
    {
        var s = new ServidorFalso().Responde("https://a.pe/", 0, Codigo(404));
        await Con(s, 3).BajarUna("https://a.pe/");
        Assert.Equal(1, s.Pedidos("https://a.pe/"));
    }

    [Fact(DisplayName = "Un error de red se reintenta y se explica")]
    public async Task SinRedTest()
    {
        var s = new ServidorFalso().Responde("https://a.pe/", 0, SinRed);
        Assert.Equal(new Fallo("https://a.pe/", "Error de red: se cortó la conexión"), (await Con(s, 2).BajarUna("https://a.pe/")).Value);
        Assert.Equal(3, s.Pedidos("https://a.pe/"));
    }
}
