Lock a = new(), b = new();

var h1 = new Thread(() =>
{
    lock (a) { Thread.Sleep(50); lock (b) Console.WriteLine("h1 tiene los dos"); }
});
var h2 = new Thread(() =>
{
    lock (b) { Thread.Sleep(50); lock (a) Console.WriteLine("h2 tiene los dos"); }
});
h1.IsBackground = h2.IsBackground = true;
h1.Start(); h2.Start();

bool terminaron = h1.Join(500) & h2.Join(500);
Console.WriteLine(terminaron ? "terminaron" : "deadlock: cada uno espera el candado del otro");
