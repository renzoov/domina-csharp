using System.Text.Json;

namespace CsvAJson;

public static class Conversor
{
    // Tarea 3: los productos como JSON, con nombres en camelCase, sangría, la fecha como "2026-01-15"
    // y las letras con tilde tal cual («Café», no «Caf\u00E9»).
    public static string AJson(IEnumerable<Producto> productos)
    {
        // TODO
        throw new NotImplementedException();
    }

    // Tarea 4: lee el CSV, escribe el JSON con los productos válidos y devuelve el informe.
    // Los dos archivos tienen que quedar cerrados al terminar, aunque algo falle.
    public static Informe Convertir(string rutaCsv, string rutaJson)
    {
        // TODO
        throw new NotImplementedException();
    }
}
