string[] entradas = ["42", "  7 ", "3.5", "mil", ""];

foreach (string e in entradas)
{
    if (int.TryParse(e, out int n))
        Console.WriteLine($"\"{e}\" → {n}");
    else
        Console.WriteLine($"\"{e}\" no es un entero");
}
