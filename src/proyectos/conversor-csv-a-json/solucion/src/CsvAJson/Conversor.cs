using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace CsvAJson;

public static class Conversor
{
    private static readonly JsonSerializerOptions Opciones = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
    };

    public static string AJson(IEnumerable<Producto> productos) => JsonSerializer.Serialize(productos, Opciones);

    public static Informe Convertir(string rutaCsv, string rutaJson)
    {
        List<Producto> productos = [];
        List<string> errores = [];
        using (var lector = new StreamReader(rutaCsv))
        {
            foreach (var (linea, campos) in LectorCsv.Filas(lector))
            {
                switch (Validador.Convertir(linea, campos).Value)
                {
                    case Producto p: productos.Add(p); break;
                    case Error e: errores.Add(e.Mensaje); break;
                }
            }
        }
        using (var escritor = new StreamWriter(rutaJson))
            escritor.Write(AJson(productos));
        return new Informe(productos.Count, errores);
    }
}
