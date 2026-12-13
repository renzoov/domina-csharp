Console.Write("Tu edad: ");
string? texto = Console.ReadLine();

if (int.TryParse(texto, out int edad))
    Console.WriteLine($"El año que viene tendrás {edad + 1}.");
else
    Console.WriteLine($"«{texto}» no es una edad válida.");
