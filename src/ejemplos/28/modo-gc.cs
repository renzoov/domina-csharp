using System.Runtime;

Console.WriteLine($"GC de servidor: {GCSettings.IsServerGC}");
Console.WriteLine($"Modo de latencia: {GCSettings.LatencyMode}");
