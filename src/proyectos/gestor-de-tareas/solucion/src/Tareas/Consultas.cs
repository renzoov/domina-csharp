namespace Tareas;

public static class Consultas
{
    public static IEnumerable<Tarea> Filtrar(IEnumerable<Tarea> tareas, Listar pedido)
    {
        if (pedido.SoloPendientes) tareas = tareas.Where(t => !t.Hecha);
        if (pedido.Etiqueta is { } etiqueta) tareas = tareas.Where(t => t.Etiquetas.Contains(etiqueta, StringComparer.OrdinalIgnoreCase));

        return pedido.Orden switch
        {
            Orden.Vence => tareas.OrderBy(t => t.Vence is null).ThenBy(t => t.Vence).ThenBy(t => t.Id),
            Orden.Prioridad => tareas.OrderByDescending(t => t.Prioridad).ThenBy(t => t.Vence is null).ThenBy(t => t.Vence).ThenBy(t => t.Id),
            _ => tareas.OrderBy(t => t.Id),
        };
    }

    public static Resumen Resumir(IEnumerable<Tarea> tareas, DateOnly hoy)
    {
        var (pendientes, hechas) = (tareas.Where(t => !t.Hecha).ToList(), tareas.Count(t => t.Hecha));
        return new Resumen(
            pendientes.Count,
            hechas,
            [.. pendientes.Where(t => t.Vence < hoy).OrderBy(t => t.Vence)],
            pendientes.SelectMany(t => t.Etiquetas).CountBy(e => e).ToDictionary());
    }

    public static string Cuando(DateOnly dia, DateOnly hoy) => (dia.DayNumber - hoy.DayNumber) switch
    {
        0 => "hoy",
        1 => "mañana",
        -1 => "ayer",
        > 1 and var n => $"en {n} días",
        var n => $"hace {-n} días",
    };
}
