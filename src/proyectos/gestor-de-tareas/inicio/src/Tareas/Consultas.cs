namespace Tareas;

// Tarea 3: las consultas de «listar», con LINQ.
public static class Consultas
{
    public static IEnumerable<Tarea> Filtrar(IEnumerable<Tarea> tareas, Listar pedido)
    {
        // TODO
        throw new NotImplementedException();
    }

    public static Resumen Resumir(IEnumerable<Tarea> tareas, DateOnly hoy)
    {
        // TODO
        throw new NotImplementedException();
    }

    // «hoy», «mañana», «ayer», «en 3 días», «hace 2 días».
    public static string Cuando(DateOnly dia, DateOnly hoy)
    {
        // TODO
        throw new NotImplementedException();
    }
}
