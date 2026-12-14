namespace Tareas;

// Tarea 4: guarda y carga el tablero en un archivo JSON.
public sealed class Almacen(string ruta)
{
    public string Ruta => ruta;

    public async Task<Tablero> CargarAsync(CancellationToken ct = default)
    {
        // TODO
        throw new NotImplementedException();
    }

    public async Task GuardarAsync(Tablero tablero, CancellationToken ct = default)
    {
        // TODO
        throw new NotImplementedException();
    }
}
