string[] entradas = ["42", "hola", "99999999999"];

foreach (string texto in entradas)
{
    try
    {
        int n = int.Parse(texto);
        Console.WriteLine($"Número: {n}");
    }
    catch (FormatException)
    {
        Console.WriteLine($"«{texto}» no es un número");
    }
    catch (OverflowException)
    {
        Console.WriteLine($"«{texto}» no cabe en un int");
    }
}
Console.WriteLine("El programa sigue");
