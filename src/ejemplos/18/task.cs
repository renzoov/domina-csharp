Task<int> calculo = Task.Run(() => Enumerable.Range(1, 1000).Sum());

int resultado = await calculo;
Console.WriteLine($"Resultado: {resultado}");
Console.WriteLine($"Estado: {calculo.Status}");

Task<string> yaHecha = Task.FromResult("listo");
Console.WriteLine(await yaHecha);

Task fallida = Task.FromException(new InvalidOperationException("sin datos"));
Console.WriteLine($"¿Falló? {fallida.IsFaulted}");
