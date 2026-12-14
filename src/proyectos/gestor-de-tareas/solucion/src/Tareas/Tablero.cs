using System.Collections.Immutable;

namespace Tareas;

public sealed record Tablero(ImmutableList<Tarea> Tareas)
{
    public static readonly Tablero Vacio = new(ImmutableList<Tarea>.Empty);

    public int ProximoId => Tareas.IsEmpty ? 1 : Tareas.Max(t => t.Id) + 1;

    public Salida Aplicar(Comando comando) => comando switch
    {
        Agregar a => Agregado(new Tarea(ProximoId, a.Titulo, a.Prioridad, a.Vence, false, a.Etiquetas)),
        Completar c => Buscar(c.Id) switch
        {
            null => new Problema($"No hay ninguna tarea {c.Id}"),
            { Hecha: true } t => new Problema($"La tarea {t.Id} ya estaba hecha"),
            var t => new Cambio(this with { Tareas = Tareas.Replace(t, t with { Hecha = true }) }, $"Hecha la tarea {t.Id}: {t.Titulo}"),
        },
        Borrar b => Buscar(b.Id) is { } t
            ? new Cambio(this with { Tareas = Tareas.Remove(t) }, $"Borrada la tarea {t.Id}: {t.Titulo}")
            : new Problema($"No hay ninguna tarea {b.Id}"),
        Listar or ErrorDeUso => new Problema("Ese comando no cambia el tablero"),
    };

    private Cambio Agregado(Tarea t) => new(this with { Tareas = Tareas.Add(t) }, $"Agregada la tarea {t.Id}: {t.Titulo}");

    private Tarea? Buscar(int id) => Tareas.Find(t => t.Id == id);
}
