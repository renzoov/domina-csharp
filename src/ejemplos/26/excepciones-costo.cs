using System.Diagnostics;

const int N = 20_000;
var reloj = Stopwatch.StartNew();
int fallos = 0;
for (int i = 0; i < N; i++)
{
    try { int.Parse("x"); }
    catch (FormatException) { fallos++; }
}
double conExcepcion = reloj.Elapsed.TotalMilliseconds;

reloj.Restart();
int fallos2 = 0;
for (int i = 0; i < N; i++)
    if (!int.TryParse("x", out _)) fallos2++;
double conTry = reloj.Elapsed.TotalMilliseconds;

Console.WriteLine($"Fallos: {fallos} y {fallos2}");
Console.WriteLine($"TryParse fue más de 10 veces más rápido: {conExcepcion / conTry > 10}");
