using System.Numerics;

Console.WriteLine(Sumar([1, 2, 3]));
Console.WriteLine(Sumar([1.5, 2.25]));
Console.WriteLine(Sumar([0.1m, 0.2m]));
Console.WriteLine(Promedio([10, 20, 31]));

T Sumar<T>(IEnumerable<T> valores) where T : INumber<T>
{
    T total = T.Zero;
    foreach (T v in valores) total += v;
    return total;
}

double Promedio<T>(T[] valores) where T : INumber<T> =>
    double.CreateChecked(Sumar(valores)) / valores.Length;
