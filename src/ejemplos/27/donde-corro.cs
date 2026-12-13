using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

Console.WriteLine($"Runtime: {RuntimeInformation.FrameworkDescription}");
Console.WriteLine($"Sistema: {RuntimeInformation.OSDescription}");
Console.WriteLine($"Arquitectura: {RuntimeInformation.ProcessArchitecture}");
Console.WriteLine($"¿Es el navegador? {OperatingSystem.IsBrowser()}");
Console.WriteLine($"¿Hay JIT dinámico? {RuntimeFeature.IsDynamicCodeCompiled}");
