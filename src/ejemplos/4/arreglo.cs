int[] notas = new int[3];          // tres enteros, todos en 0
notas[0] = 15;
notas[2] = 18;
Console.WriteLine($"{notas[0]} {notas[1]} {notas[2]}");
Console.WriteLine($"Largo: {notas.Length}");

string[] dias = ["lunes", "martes", "miércoles"];
foreach (string d in dias)
    Console.Write($"{d} ");
Console.WriteLine();
