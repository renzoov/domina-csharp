List<int> numeros = [1, 2, 3];

var dobles = numeros.Select(n =>
{
    Console.WriteLine($"  calculando {n}");
    return n * 2;
});
Console.WriteLine("Consulta creada (todavía no se calculó nada)");

numeros.Add(4);

foreach (int d in dobles) Console.WriteLine(d);

Console.WriteLine("Otra vez:");
Console.WriteLine(dobles.Sum());
