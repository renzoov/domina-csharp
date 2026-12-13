// args: lo que escribes después de «dotnet run --» llega aquí, como un arreglo de textos.
// En el navegador no hay línea de comandos, así que el arreglo llega vacío.
Console.WriteLine($"Recibí {args.Length} argumentos.");
foreach (string a in args)
    Console.WriteLine($"- {a}");
