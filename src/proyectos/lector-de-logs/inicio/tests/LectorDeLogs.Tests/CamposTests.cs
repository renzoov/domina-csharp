using LectorDeLogs;

public class CamposTests
{
    const string Linea = "2026-03-14T10:22:31Z WARN GET /usuarios/yo 404 7ms";

    [Theory(DisplayName = "Campo corta el campo pedido")]
    [InlineData(0, "2026-03-14T10:22:31Z")]
    [InlineData(1, "WARN")]
    [InlineData(3, "/usuarios/yo")]
    [InlineData(5, "7ms")]
    public void Corta(int indice, string esperado) => Assert.Equal(esperado, Analizador.Campo(Linea, indice).ToString());

    [Fact(DisplayName = "Pedir un campo que no está lanza FormatException")]
    public void NoEsta() => Assert.Throws<FormatException>(() => { Analizador.Campo("a b c", 3); });

    [Theory(DisplayName = "LeerNivel reconoce INFO, WARN y ERROR")]
    [InlineData("x INFO y", Nivel.Info)]
    [InlineData("x WARN y", Nivel.Warn)]
    [InlineData("x ERROR y", Nivel.Error)]
    public void Niveles(string linea, Nivel esperado) => Assert.Equal(esperado, Analizador.LeerNivel(linea));

    [Fact(DisplayName = "Un nivel desconocido lanza FormatException")]
    public void Desconocido() => Assert.Throws<FormatException>(() => Analizador.LeerNivel("x DEBUG y"));

    [Fact(DisplayName = "Campo y LeerNivel no piden memoria")]
    public void SinMemoria()
    {
        long bytes = Medir.Bytes(() =>
        {
            for (int i = 0; i < 1000; i++) { Analizador.Campo(Linea, 3); Analizador.LeerNivel(Linea); }
        });
        Assert.True(bytes == 0, $"pidieron {bytes} bytes en 1000 vueltas: ¿un Split, Substring o ToString?");
    }
}
