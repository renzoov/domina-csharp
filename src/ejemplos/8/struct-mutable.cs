var puntos = new List<Punto> { new() { X = 1 } };
var p = puntos[0];
p.X = 99;                 // cambia la copia, no el de la lista
Console.WriteLine(puntos[0].X);

Punto[] arreglo = [new() { X = 1 }];
arreglo[0].X = 99;        // en un arreglo sí se modifica en el lugar
Console.WriteLine(arreglo[0].X);

struct Punto { public int X; }
