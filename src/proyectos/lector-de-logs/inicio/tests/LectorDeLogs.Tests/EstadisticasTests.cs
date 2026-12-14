using LectorDeLogs;

public class EstadisticasTests
{
    [Fact(DisplayName = "Cuenta líneas, errores y pedidos por ruta")]
    public void Cuenta()
    {
        var e = new Estadisticas();
        e.Agregar("f INFO GET /a 200 10ms");
        e.Agregar("f ERROR GET /a 500 30ms");
        e.Agregar("f WARN GET /b 404 5ms");
        Assert.Equal(3, e.Lineas);
        Assert.Equal(1, e.Errores);
        Assert.Equal(new Ruta(2, 40), e.PorRuta["/a"]);
        Assert.Equal(new Ruta(1, 5), e.PorRuta["/b"]);
    }

    [Fact(DisplayName = "Da lo mismo que la versión ingenua")]
    public void ComoIngenuo()
    {
        var lineas = Generador.Lineas(3000).ToList();
        var e = new Estadisticas();
        foreach (var l in lineas) e.Agregar(l);
        var (n, errores, porRuta) = Ingenuo.Analizar(new StringReader(string.Join('\n', lineas)));
        Assert.Equal(n, e.Lineas);
        Assert.Equal(errores, e.Errores);
        Assert.Equal(porRuta.OrderBy(kv => kv.Key), e.PorRuta.OrderBy(kv => kv.Key));
    }

    [Fact(DisplayName = "Una ruta que ya está no crea ningún string")]
    public void SinMemoria()
    {
        var lineas = Generador.Lineas(2000).ToArray();
        var e = new Estadisticas();
        long bytes = Medir.Bytes(() => { foreach (var l in lineas) e.Agregar(l); });
        Assert.True(bytes == 0, $"pidieron {bytes} bytes para 2000 líneas de rutas conocidas: busca en el diccionario con el span, no con un string");
    }
}
