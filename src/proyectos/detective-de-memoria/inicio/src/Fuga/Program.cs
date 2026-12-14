using System.Diagnostics;
using Fuga;

// dotnet run -c Release --project src/Fuga [segundos]
int segundos = args.Length > 0 ? int.Parse(args[0]) : int.MaxValue;
Console.WriteLine($"Fuga · pid {Environment.ProcessId} · Ctrl+C para salir");
Console.WriteLine($"En otra terminal: dotnet-counters monitor -n Fuga");

var servidor = new Servidor();
var total = Stopwatch.StartNew();
var reloj = Stopwatch.StartNew();
while (total.Elapsed.TotalSeconds < segundos)
{
    // Más de mil pedidos por segundo.
    for (int i = 0; i < 100; i++) servidor.Atender(Stream.Null);
    Thread.Sleep(50);

    if (reloj.Elapsed.TotalSeconds >= 2)
    {
        reloj.Restart();
        Console.WriteLine($"{total.Elapsed.TotalSeconds,4:0} s · {servidor.Atendidos,8:N0} pedidos · heap {GC.GetTotalMemory(false) / 1048576,4} MB · gen2: {GC.CollectionCount(2),3}");
    }
}
