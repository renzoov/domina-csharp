using LectorDeLogs;

public class NumerosTests
{
    [Theory(DisplayName = "LeerEstado lee el código de estado")]
    [InlineData("f INFO GET / 200 3ms", 200)]
    [InlineData("f ERROR POST /pagar 500 98ms", 500)]
    public void Estado(string linea, int esperado) => Assert.Equal(esperado, Analizador.LeerEstado(linea));

    [Theory(DisplayName = "LeerDuracion lee los milisegundos sin el «ms»")]
    [InlineData("f INFO GET / 200 3ms", 3)]
    [InlineData("f INFO GET / 200 1250ms", 1250)]
    public void Duracion(string linea, int esperado) => Assert.Equal(esperado, Analizador.LeerDuracion(linea));

    [Theory(DisplayName = "Una duración mal escrita lanza FormatException")]
    [InlineData("f INFO GET / 200 35")]
    [InlineData("f INFO GET / 200 rapido")]
    public void Mal(string linea) => Assert.Throws<FormatException>(() => Analizador.LeerDuracion(linea));

    [Fact(DisplayName = "Leer los números no pide memoria")]
    public void SinMemoria()
    {
        const string linea = "2026-03-14T10:22:31Z INFO GET /productos 200 35ms";
        long bytes = Medir.Bytes(() =>
        {
            for (int i = 0; i < 1000; i++) { Analizador.LeerEstado(linea); Analizador.LeerDuracion(linea); }
        });
        Assert.True(bytes == 0, $"pidieron {bytes} bytes en 1000 vueltas: int.Parse acepta un ReadOnlySpan<char>");
    }
}
