using System.Runtime.Loader;

int antes = AssemblyLoadContext.Default.Assemblies.Count();
AssemblyLoadEventHandler avisar = (_, e) => Console.WriteLine($"  cargado: {e.LoadedAssembly.GetName().Name}");
AppDomain.CurrentDomain.AssemblyLoad += avisar;

Console.WriteLine($"Ensamblados cargados al empezar: {antes}");
Console.WriteLine("Uso BigInteger por primera vez…");
UsarNumeros();
Console.WriteLine("Lo uso otra vez…");
UsarNumeros();

AppDomain.CurrentDomain.AssemblyLoad -= avisar;

static void UsarNumeros() =>
    Console.WriteLine("  2^100 = " + System.Numerics.BigInteger.Pow(2, 100));
