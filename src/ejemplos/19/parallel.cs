using System.Diagnostics;

int[] numeros = Enumerable.Range(1, 40).ToArray();

var reloj = Stopwatch.StartNew();
long secuencial = numeros.Select(EsPrimoLento).Count(x => x);
long tSec = reloj.ElapsedMilliseconds;

reloj.Restart();
int paralelo = 0;
Parallel.ForEach(numeros, n => { if (EsPrimoLento(n)) Interlocked.Increment(ref paralelo); });
long tPar = reloj.ElapsedMilliseconds;

Console.WriteLine($"Primos: {secuencial} y {paralelo}");
Console.WriteLine($"En paralelo fue más rápido: {tPar < tSec}");

static bool EsPrimoLento(int n)
{
    Thread.SpinWait(2_000_000);    // simula un cálculo pesado
    if (n < 2) return false;
    for (int i = 2; i * i <= n; i++) if (n % i == 0) return false;
    return true;
}
