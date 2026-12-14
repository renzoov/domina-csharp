public static class Central
{
    // Paso 4: llama a accion solo cuando se cumple condicion; Dispose() da de baja.
    public static IDisposable Suscribir(Sensor sensor, Func<Lectura, bool> condicion, Action<Lectura> accion)
    {
        throw new NotImplementedException();
    }
}
