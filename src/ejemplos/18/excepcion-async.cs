Task<int> t = DividirAsync(10, 0);
Console.WriteLine("La tarea se creó sin lanzar nada");

try
{
    int r = await t;
}
catch (DivideByZeroException e)
{
    Console.WriteLine($"Capturada al esperar: {e.Message}");
}
Console.WriteLine($"¿Falló la tarea? {t.IsFaulted}");

async Task<int> DividirAsync(int a, int b)
{
    await Task.Delay(10);
    return a / b;
}
