using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tareas;

public sealed class Almacen(string ruta)
{
    // Web: camelCase y sin distinguir mayúsculas al leer. Las prioridades, en palabras.
    private static readonly JsonSerializerOptions Opciones = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public string Ruta => ruta;

    public async Task<Tablero> CargarAsync(CancellationToken ct = default)
    {
        if (!File.Exists(ruta)) return Tablero.Vacio;
        await using var archivo = File.OpenRead(ruta);
        try
        {
            var tareas = await JsonSerializer.DeserializeAsync<ImmutableList<Tarea>>(archivo, Opciones, ct);
            return new Tablero(tareas ?? []);
        }
        catch (JsonException e)
        {
            throw new InvalidDataException($"{Path.GetFileName(ruta)} está dañado: {e.Message}", e);
        }
    }

    public async Task GuardarAsync(Tablero tablero, CancellationToken ct = default)
    {
        // Primero a un temporal y después se reemplaza: si algo falla a la mitad, el archivo viejo sigue entero.
        string temporal = ruta + ".tmp";
        await using (var archivo = File.Create(temporal))
            await JsonSerializer.SerializeAsync(archivo, tablero.Tareas, Opciones, ct);
        File.Move(temporal, ruta, overwrite: true);
    }
}
