using System.Diagnostics;
using System.Runtime.CompilerServices;

for (int i = 1; i <= 4; i++)
{
    long antes = Stopwatch.GetTimestamp();
    Calcular(i);
    double us = Stopwatch.GetElapsedTime(antes).TotalMicroseconds;
    Console.WriteLine($"Llamada {i}: {(i == 1 ? "incluye compilar con el JIT" : "código ya compilado")}, {(us > 50 ? "lenta" : "rápida")}");
}

[MethodImpl(MethodImplOptions.NoInlining)]
static double Calcular(int n)
{
    double r = 0;
    for (int k = 1; k <= 100; k++) r += Math.Sqrt(k * n);
    return r;
}
