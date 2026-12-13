try
{
    int[] datos = [1, 2, 3];
    Console.WriteLine(datos[5]);
}
catch (Exception e)
{
    Console.WriteLine($"Tipo: {e.GetType().Name}");
    Console.WriteLine($"Es IndexOutOfRange: {e is IndexOutOfRangeException}");
    Console.WriteLine($"Tiene traza: {e.StackTrace is not null}");
}
