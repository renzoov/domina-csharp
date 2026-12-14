using System.Collections.Immutable;
using Tareas;

static class Datos
{
    public static readonly DateOnly Hoy = new(2026, 12, 13);

    public static Tarea T(int id, string titulo, Prioridad p = Prioridad.Media, DateOnly? vence = null, bool hecha = false, params string[] etiquetas) =>
        new(id, titulo, p, vence, hecha, etiquetas);

    public static Tablero Con(params Tarea[] tareas) => new([.. tareas]);

    public static int[] Ids(IEnumerable<Tarea> tareas) => [.. tareas.Select(t => t.Id)];
}
