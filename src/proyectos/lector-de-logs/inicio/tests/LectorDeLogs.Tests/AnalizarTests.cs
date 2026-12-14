using LectorDeLogs;

public class AnalizarTests
{
    [Fact(DisplayName = "Analizar da lo mismo que la versión ingenua")]
    public void ComoIngenuo()
    {
        var texto = string.Join("\r\n", Generador.Lineas(30_000, semilla: 3)) + "\r\n";
        var e = LectorDeLineas.Analizar(new StringReader(texto));
        var (n, errores, porRuta) = Ingenuo.Analizar(new StringReader(texto));
        Assert.Equal(n, e.Lineas);
        Assert.Equal(errores, e.Errores);
        Assert.Equal(porRuta.OrderBy(kv => kv.Key), e.PorRuta.OrderBy(kv => kv.Key));
    }

    [Fact(DisplayName = "100 000 líneas piden menos de 16 KB (la versión ingenua, megas)")]
    public void SinMemoria()
    {
        var texto = string.Join('\n', Generador.Lineas(100_000));
        long tuya = Medir.Bytes(() => LectorDeLineas.Analizar(new StringReader(texto)));
        long ingenua = Medir.Bytes(() => Ingenuo.Analizar(new StringReader(texto)));
        Assert.True(tuya < 16_384, $"tu versión pidió {tuya / 1024} KB; la ingenua, {ingenua / 1048576} MB");
    }

    [Fact(DisplayName = "Funciona leyendo un archivo de verdad")]
    public void Archivo()
    {
        var ruta = Path.GetTempFileName();
        try
        {
            Generador.Escribir(ruta, 5000);
            using var lector = new StreamReader(ruta);
            var e = LectorDeLineas.Analizar(lector);
            Assert.Equal(5000, e.Lineas);
            Assert.Equal(5000, e.PorRuta.Values.Sum(r => r.Pedidos));
        }
        finally { File.Delete(ruta); }
    }
}
