Task a = A();
Task b = B();
Console.WriteLine("main");
await Task.WhenAll(a, b);
Console.WriteLine("fin");

async Task A()
{
    Console.WriteLine("A1");
    await Task.Delay(150);
    Console.WriteLine("A2");
}

async Task B()
{
    Console.WriteLine("B1");
    await Task.Delay(50);
    Console.WriteLine("B2");
}
