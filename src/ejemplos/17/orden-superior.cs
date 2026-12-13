Func<decimal, decimal> conIgv = p => p * 1.18m;
Func<decimal, decimal> conDescuento = p => p * 0.9m;
Func<decimal, decimal> redondear = p => Math.Round(p, 2);

var precioFinal = Componer(conDescuento, conIgv, redondear);
Console.WriteLine(precioFinal(100m));

var reintentar3 = Reintentar(3);
int intentos = 0;
string r = reintentar3(() => ++intentos < 3 ? throw new Exception("falló") : "ok");
Console.WriteLine($"{r} tras {intentos} intentos");

Func<T, T> Componer<T>(params Func<T, T>[] pasos) =>
    x => pasos.Aggregate(x, (acc, f) => f(acc));

Func<Func<string>, string> Reintentar(int veces) => accion =>
{
    for (int i = 1; ; i++)
    {
        try { return accion(); }
        catch when (i < veces) { Console.WriteLine($"  intento {i} falló"); }
    }
};
