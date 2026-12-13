List<int> numeros = [1, 2, 3];

var foto = numeros.Select(n => n * 10).ToList();   // se ejecuta ya
var consulta = numeros.Select(n => n * 10);        // se ejecuta al recorrerla

numeros.Add(4);

Console.WriteLine($"ToList:   {string.Join(", ", foto)}");
Console.WriteLine($"Diferida: {string.Join(", ", consulta)}");
Console.WriteLine($"Count:    {consulta.Count()}");
