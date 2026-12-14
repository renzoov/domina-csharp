using System.Globalization;
using CsvAJson;

public class ValidacionTests
{
    private static string? ErrorDe(Fila f) => f.Value is Error e ? e.Mensaje : null;

    [Fact(DisplayName = "Una fila correcta da un Producto")]
    public void Correcta() => Assert.Equal(
        new Producto("CAF-01", "Café", 25.50m, 40, new DateOnly(2026, 1, 15)),
        Validador.Convertir(2, ["CAF-01", "Café", "25.50", "40", "2026-01-15"]).Value);

    [Fact(DisplayName = "El precio usa punto decimal en cualquier idioma")]
    public void Cultura()
    {
        var antes = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("es-ES"); // aquí el separador decimal es la coma
            var f = Validador.Convertir(2, ["CAF-01", "Café", "25.50", "40", "2026-01-15"]);
            Assert.Equal(25.50m, Assert.IsType<Producto>(f.Value).Precio);
        }
        finally { CultureInfo.CurrentCulture = antes; }
    }

    [Theory(DisplayName = "Explica cada error con su número de línea")]
    [InlineData(new[] { "A", "B" }, "Línea 7: se esperaban 5 campos y hay 2")]
    [InlineData(new[] { " ", "Café", "1", "1", "2026-01-01" }, "Línea 7: falta el código")]
    [InlineData(new[] { "A", "Café", "abc", "1", "2026-01-01" }, "Línea 7: el precio «abc» no es un número")]
    [InlineData(new[] { "A", "Café", "1", "-3", "2026-01-01" }, "Línea 7: el stock «-3» no es válido")]
    [InlineData(new[] { "A", "Café", "1", "2.5", "2026-01-01" }, "Línea 7: el stock «2.5» no es válido")]
    [InlineData(new[] { "A", "Café", "1", "1", "15/01/2026" }, "Línea 7: la fecha «15/01/2026» no tiene el formato AAAA-MM-DD")]
    public void Errores(string[] campos, string mensaje) => Assert.Equal(mensaje, ErrorDe(Validador.Convertir(7, campos)));

    [Fact(DisplayName = "Quita los espacios de los bordes de cada campo")]
    public void Recorta() => Assert.Equal("Café", Assert.IsType<Producto>(Validador.Convertir(2, [" CAF-01 ", " Café ", " 25.50 ", " 40 ", " 2026-01-15 "]).Value).Nombre);
}
