public static class Condiciones
{
    // Paso 2: funciones que devuelven funciones.
    public static Func<Lectura, bool> MayorQue(double limite)
    {
        throw new NotImplementedException();
    }

    public static Func<Lectura, bool> DelSensor(string nombre)
    {
        throw new NotImplementedException();
    }

    public static Func<Lectura, bool> Y(Func<Lectura, bool> a, Func<Lectura, bool> b)
    {
        throw new NotImplementedException();
    }

    // Paso 3: una condición «mayor que» por cada límite. ¿Por qué falla al usarlas?
    public static List<Func<Lectura, bool>> Niveles(double[] limites)
    {
        List<Func<Lectura, bool>> niveles = [];
        for (int i = 0; i < limites.Length; i++)
            niveles.Add(l => l.Valor > limites[i]);
        return niveles;
    }
}
