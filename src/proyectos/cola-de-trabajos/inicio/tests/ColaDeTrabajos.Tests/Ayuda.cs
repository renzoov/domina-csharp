using ColaDeTrabajos;

static class Ayuda
{
    // Encola los trabajos desde varios productores a la vez y cierra la cola al terminar.
    public static Task Producir(ColaDeTrabajos.ColaDeTrabajos cola, int productores, int porProductor) =>
        Task.WhenAll(Enumerable.Range(0, productores).Select(p => Task.Run(async () =>
        {
            for (int i = 0; i < porProductor; i++) await cola.Encolar(new Trabajo(p * porProductor + i));
        }))).ContinueWith(_ => cola.Cerrar());
}
