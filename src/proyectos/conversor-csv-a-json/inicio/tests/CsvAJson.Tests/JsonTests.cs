using CsvAJson;

public class JsonTests
{
    [Fact(DisplayName = "Escribe el JSON en camelCase, con sangría y la fecha AAAA-MM-DD")]
    public void Formato() => Assert.Equal(
        """
        [
          {
            "codigo": "CAF-01",
            "nombre": "Café",
            "precio": 25.50,
            "stock": 40,
            "alta": "2026-01-15"
          }
        ]
        """.ReplaceLineEndings("\n"),
        Conversor.AJson([new Producto("CAF-01", "Café", 25.50m, 40, new DateOnly(2026, 1, 15))]).ReplaceLineEndings("\n"));

    [Fact(DisplayName = "Una lista vacía es []")]
    public void Vacia() => Assert.Equal("[]", Conversor.AJson([]));

    [Fact(DisplayName = "Las comillas del texto quedan escapadas")]
    public void Escapa() => Assert.Contains("\\u0022", Conversor.AJson([new Producto("A", "Taza \"grande\"", 1m, 1, new DateOnly(2026, 1, 1))]));
}
