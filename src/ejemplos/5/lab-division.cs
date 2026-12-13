// Calcula a / b para cada par. Si b es 0, escribe «No se puede dividir por cero».
// Pase lo que pase, escribe «Listo» al final de cada intento (usa finally).
(int a, int b)[] pares = [(10, 2), (7, 0), (9, 3)];
foreach (var (a, b) in pares)
{
    try
    {
        Console.WriteLine(a / b);
    }
    catch (DivideByZeroException)
    {
        Console.WriteLine("No se puede dividir por cero");
    }
    finally
    {
        Console.WriteLine("Listo");
    }
}
