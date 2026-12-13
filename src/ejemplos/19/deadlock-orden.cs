Lock a = new(), b = new();

// Solución: los dos toman los candados en el mismo orden
var h1 = new Thread(() => { lock (a) { Thread.Sleep(50); lock (b) Console.WriteLine("h1 tiene los dos"); } });
var h2 = new Thread(() => { lock (a) { Thread.Sleep(50); lock (b) Console.WriteLine("h2 tiene los dos"); } });
h1.Start(); h2.Start();
h1.Join(); h2.Join();
Console.WriteLine("terminaron");
