// El sistema de tipos común (CTS): las palabras clave de C# son alias de tipos de .NET
Console.WriteLine(typeof(int) == typeof(System.Int32));
Console.WriteLine($"int → {typeof(int).FullName}, string → {typeof(string).FullName}, decimal → {typeof(decimal).FullName}");

// Todo deriva de object, incluso los tipos por valor
Console.WriteLine($"int hereda de {typeof(int).BaseType!.Name}, que hereda de {typeof(ValueType).BaseType!.Name}");
Console.WriteLine($"¿int es tipo por valor? {typeof(int).IsValueType}; ¿string? {typeof(string).IsValueType}");

// Un mismo tipo, usado desde cualquier lenguaje de .NET
object[] cosas = [42, "texto", 3.5, DateTime.MinValue, new List<int>()];
foreach (var c in cosas)
    Console.WriteLine($"{c.GetType().Name,-10} en {c.GetType().Assembly.GetName().Name}");
