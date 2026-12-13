int[] valores = [3, 1, 2];
List<int> lista = [with(capacity: 32), .. valores];
Console.WriteLine($"{lista.Count} elementos, capacidad {lista.Capacity}");

HashSet<string> nombres = [with(StringComparer.OrdinalIgnoreCase), "Ada", "ADA", "Grace"];
Console.WriteLine(nombres.Count);
