using System.Runtime.CompilerServices;

static class Recolector
{
    // Crea un objeto en otro método (para que ninguna variable de la prueba lo siga apuntando),
    // y devuelve solo una referencia débil: una que no impide que el recolector lo libere.
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static WeakReference Crear(Func<object> crear) => new(crear());

    // Pasa el recolector a fondo, y dice si el objeto sigue vivo.
    public static bool SigueVivo(WeakReference referencia)
    {
        for (int i = 0; i < 3; i++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        return referencia.IsAlive;
    }
}
