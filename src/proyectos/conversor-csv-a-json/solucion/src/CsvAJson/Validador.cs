using System.Globalization;

namespace CsvAJson;

public static class Validador
{
    public static Fila Convertir(int linea, string[] campos)
    {
        if (campos.Length != 5) return new Error($"Línea {linea}: se esperaban 5 campos y hay {campos.Length}");
        var c = campos.Select(x => x.Trim()).ToArray();

        if (c[0].Length == 0) return new Error($"Línea {linea}: falta el código");
        if (!decimal.TryParse(c[2], NumberStyles.Number, CultureInfo.InvariantCulture, out var precio))
            return new Error($"Línea {linea}: el precio «{c[2]}» no es un número");
        if (!int.TryParse(c[3], NumberStyles.None, CultureInfo.InvariantCulture, out var stock))
            return new Error($"Línea {linea}: el stock «{c[3]}» no es válido");
        if (!DateOnly.TryParseExact(c[4], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var alta))
            return new Error($"Línea {linea}: la fecha «{c[4]}» no tiene el formato AAAA-MM-DD");

        return new Producto(c[0], c[1], precio, stock, alta);
    }
}
