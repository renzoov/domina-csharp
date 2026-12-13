using System.Runtime.InteropServices;

Console.WriteLine($"Runtime: {RuntimeInformation.FrameworkDescription}");
Console.WriteLine($"Sistema: {RuntimeInformation.OSDescription}");
Console.WriteLine($"Arquitectura del proceso: {RuntimeInformation.ProcessArchitecture}");
Console.WriteLine($"¿64 bits? {Environment.Is64BitProcess}");
Console.WriteLine($"GC de servidor: {System.Runtime.GCSettings.IsServerGC}");
Console.WriteLine($"Procesadores: {Environment.ProcessorCount}");
