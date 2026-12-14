using Descargador;
using static ServidorFalso;

public class UnaPaginaTests
{
    [Fact(DisplayName = "Una página que responde bien da una Pagina con sus bytes")]
    public async Task Bien()
    {
        var s = new ServidorFalso().Responde("https://a.pe/", 0, Ok(1234));
        var d = await new Descargador.Descargador(s.Cliente()).BajarUna("https://a.pe/");
        Assert.Equal(new Pagina("https://a.pe/", 200, 1234), d.Value);
    }

    [Fact(DisplayName = "Un 404 da un Fallo «HTTP 404»")]
    public async Task NoExiste()
    {
        var s = new ServidorFalso();
        var d = await new Descargador.Descargador(s.Cliente()).BajarUna("https://a.pe/nada");
        Assert.Equal(new Fallo("https://a.pe/nada", "HTTP 404"), d.Value);
    }

    [Fact(DisplayName = "No bloquea el hilo mientras espera")]
    public async Task Asincrono()
    {
        var s = new ServidorFalso().Responde("https://a.pe/", 300, Ok());
        var tarea = new Descargador.Descargador(s.Cliente()).BajarUna("https://a.pe/");
        Assert.False(tarea.IsCompleted, "BajarUna terminó antes de que el servidor respondiera: ¿usaste .Result o .Wait()?");
        await tarea;
    }
}
