PuntoS s1 = new(1, 2);
PuntoS s2 = s1;
s2.X = 100;
Console.WriteLine($"struct: s1.X = {s1.X}");

PuntoC c1 = new(1, 2);
PuntoC c2 = c1;
c2.X = 100;
Console.WriteLine($"class:  c1.X = {c1.X}");

struct PuntoS(int x, int y) { public int X = x; public int Y = y; }
class PuntoC(int x, int y) { public int X = x; public int Y = y; }
