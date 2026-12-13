(string, int) par = ("Ada", 36);
Console.WriteLine($"{par.Item1} tiene {par.Item2} años");

(string Nombre, int Edad) persona = ("Grace", 85);
Console.WriteLine($"{persona.Nombre} tiene {persona.Edad} años");

var punto = (X: 3, Y: 4);
Console.WriteLine(punto);
Console.WriteLine(punto == (3, 4));
