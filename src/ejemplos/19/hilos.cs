var hilo = new Thread(() =>
{
    for (int i = 1; i <= 3; i++)
    {
        Console.WriteLine($"  [secundario] paso {i}");
        Thread.Sleep(30);
    }
});
hilo.Start();

for (int i = 1; i <= 3; i++)
{
    Console.WriteLine($"[principal] paso {i}");
    Thread.Sleep(30);
}
hilo.Join();     // esperar a que termine
Console.WriteLine("los dos terminaron");
