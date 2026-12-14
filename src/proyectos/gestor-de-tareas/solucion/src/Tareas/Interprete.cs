using System.Globalization;

namespace Tareas;

public static class Interprete
{
    public const string Uso = """
        Uso:
          tareas agregar "<título>" [--prioridad baja|media|alta] [--vence AAAA-MM-DD] [--etiqueta <e>]…
          tareas hecha <id>
          tareas borrar <id>
          tareas listar [--pendientes] [--etiqueta <e>] [--orden id|vence|prioridad]
        """;

    public static Comando Leer(string[] args) => args switch
    {
        [] => new ErrorDeUso(Uso),
        ["agregar", var titulo, .. var resto] when !string.IsNullOrWhiteSpace(titulo) && !titulo.StartsWith("--") => LeerAgregar(titulo.Trim(), resto),
        ["agregar", ..] => new ErrorDeUso("Falta el título"),
        ["hecha", var id] => LeerId(id) is int n ? new Completar(n) : new ErrorDeUso("El id tiene que ser un número"),
        ["borrar", var id] => LeerId(id) is int n ? new Borrar(n) : new ErrorDeUso("El id tiene que ser un número"),
        ["hecha" or "borrar"] => new ErrorDeUso("Falta el id"),
        ["hecha" or "borrar", ..] => new ErrorDeUso("Sobran argumentos después del id"),
        ["listar", .. var resto] => LeerListar(resto),
        [var otro, ..] => new ErrorDeUso($"Comando desconocido: {otro}"),
    };

    private static int? LeerId(string texto) => int.TryParse(texto, CultureInfo.InvariantCulture, out var n) ? n : null;

    private static Comando LeerAgregar(string titulo, string[] resto)
    {
        var prioridad = Prioridad.Media;
        DateOnly? vence = null;
        var etiquetas = new List<string>();

        for (int i = 0; i < resto.Length; i++)
        {
            string opcion = resto[i];
            if (opcion is not ("--prioridad" or "--vence" or "--etiqueta")) return new ErrorDeUso($"Opción desconocida: {opcion}");
            if (i + 1 == resto.Length) return new ErrorDeUso($"Falta el valor de {opcion}");
            string valor = resto[++i];

            switch (opcion)
            {
                case "--prioridad":
                    if (LeerPrioridad(valor) is not { } p) return new ErrorDeUso($"Prioridad desconocida: {valor}");
                    prioridad = p;
                    break;
                case "--vence":
                    if (!DateOnly.TryParseExact(valor, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dia))
                        return new ErrorDeUso($"Fecha inválida: {valor}");
                    vence = dia;
                    break;
                default:
                    etiquetas.Add(valor.TrimStart('#').ToLowerInvariant());
                    break;
            }
        }
        return new Agregar(titulo, prioridad, vence, etiquetas);
    }

    private static Prioridad? LeerPrioridad(string texto) => texto.ToLowerInvariant() switch
    {
        "baja" => Prioridad.Baja,
        "media" => Prioridad.Media,
        "alta" => Prioridad.Alta,
        _ => null,
    };

    private static Comando LeerListar(string[] resto)
    {
        bool pendientes = false;
        string? etiqueta = null;
        var orden = Orden.Id;

        for (int i = 0; i < resto.Length; i++)
        {
            switch (resto[i])
            {
                case "--pendientes":
                    pendientes = true;
                    break;
                case "--etiqueta" or "--orden" when i + 1 == resto.Length:
                    return new ErrorDeUso($"Falta el valor de {resto[i]}");
                case "--etiqueta":
                    etiqueta = resto[++i].TrimStart('#').ToLowerInvariant();
                    break;
                case "--orden":
                    string valor = resto[++i];
                    Orden? leido = valor.ToLowerInvariant() switch { "id" => Orden.Id, "vence" => Orden.Vence, "prioridad" => Orden.Prioridad, _ => null };
                    if (leido is not { } o) return new ErrorDeUso($"Orden desconocido: {valor}");
                    orden = o;
                    break;
                default:
                    return new ErrorDeUso($"Opción desconocida: {resto[i]}");
            }
        }
        return new Listar(pendientes, etiqueta, orden);
    }
}
