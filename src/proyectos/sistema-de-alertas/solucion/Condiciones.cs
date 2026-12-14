public static class Condiciones
{
    public static Func<Lectura, bool> MayorQue(double limite) => l => l.Valor > limite;

    public static Func<Lectura, bool> DelSensor(string nombre) => l => l.Sensor == nombre;

    public static Func<Lectura, bool> Y(Func<Lectura, bool> a, Func<Lectura, bool> b) => l => a(l) && b(l);

    public static List<Func<Lectura, bool>> Niveles(double[] limites)
    {
        List<Func<Lectura, bool>> niveles = [];
        for (int i = 0; i < limites.Length; i++)
        {
            var limite = limites[i];
            niveles.Add(l => l.Valor > limite);
        }
        return niveles;
    }
}
