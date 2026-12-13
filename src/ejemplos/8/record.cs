var p1 = new Persona("Ada", "Lovelace", 1815);
var p2 = new Persona("Ada", "Lovelace", 1815);

Console.WriteLine(p1);
Console.WriteLine(p1 == p2);
Console.WriteLine(ReferenceEquals(p1, p2));

var p3 = p1 with { Anio = 1816 };
Console.WriteLine(p3);

var (nombre, apellido, _) = p1;
Console.WriteLine($"{apellido}, {nombre}");

record Persona(string Nombre, string Apellido, int Anio);
