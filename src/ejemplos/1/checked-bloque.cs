long poblacion = 8_200_000_000;
int comoInt = unchecked((int)poblacion);
Console.WriteLine($"Sin comprobar: {comoInt}");

try
{
    int comprobado = checked((int)poblacion);
    Console.WriteLine(comprobado);
}
catch (OverflowException e)
{
    Console.WriteLine($"Con checked: {e.GetType().Name}");
}
