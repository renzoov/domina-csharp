int[] ventas = [120, 80, 310, 45, 200];
var (minimo, maximo, promedio) = Estadisticas(ventas);
Console.WriteLine($"Mín {minimo}, máx {maximo}, promedio {promedio}");

(int Min, int Max, double Promedio) Estadisticas(int[] datos)
{
    int min = datos[0], max = datos[0], suma = 0;
    foreach (int d in datos)
    {
        if (d < min) min = d;
        if (d > max) max = d;
        suma += d;
    }
    return (min, max, (double)suma / datos.Length);
}
