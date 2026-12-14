public static class Central
{
    public static IDisposable Suscribir(Sensor sensor, Func<Lectura, bool> condicion, Action<Lectura> accion)
    {
        Action<Lectura> manejador = l => { if (condicion(l)) accion(l); };
        sensor.Midio += manejador;
        return new Baja(() => sensor.Midio -= manejador);
    }
}
