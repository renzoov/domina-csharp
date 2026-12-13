int[] arreglo = [1, 2, 3];
List<int> lista = [4, 5];
HashSet<int> conjunto = [6, 6, 7];
Span<int> tramo = [8, 9];
int[] vacio = [];

int[] todo = [0, .. arreglo, .. lista, .. conjunto, 10];
Console.WriteLine(string.Join(" ", todo));
Console.WriteLine($"{vacio.Length} {conjunto.Count} {tramo.Length}");
