var a = new Coordenada(-12.05, -77.04);
var b = a with { Longitud = -77.03 };
Console.WriteLine(a);
Console.WriteLine(b);
Console.WriteLine(a == b);
Console.WriteLine(a.Equals(new Coordenada(-12.05, -77.04)));

Coordenada vacia = default;
Console.WriteLine(vacia);

readonly record struct Coordenada(double Latitud, double Longitud);
