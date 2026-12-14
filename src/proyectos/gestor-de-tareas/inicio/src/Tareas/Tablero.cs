using System.Collections.Immutable;

namespace Tareas;

// Tarea 2: el tablero no cambia nunca: aplicar un comando devuelve uno nuevo.
public sealed record Tablero(ImmutableList<Tarea> Tareas)
{
    public static readonly Tablero Vacio = new(ImmutableList<Tarea>.Empty);

    public int ProximoId => Tareas.IsEmpty ? 1 : Tareas.Max(t => t.Id) + 1;

    public Salida Aplicar(Comando comando)
    {
        // TODO
        throw new NotImplementedException();
    }
}
