// Tipo por valor: se copia el contenido
Color c1 = new(255, 0, 0);
Color c2 = c1;
c2.R = 0;
Console.WriteLine($"c1.R = {c1.R}, c2.R = {c2.R}");

// Tipo por referencia: se copia la flecha
Lienzo l1 = new() { Fondo = "blanco" };
Lienzo l2 = l1;
l2.Fondo = "negro";
Console.WriteLine($"l1.Fondo = {l1.Fondo}");

// Pasar a un método es otra asignación
Aclarar(c1);
Pintar(l1);
Console.WriteLine($"{c1.R} {l1.Fondo}");

void Aclarar(Color c) => c.R = 0;
void Pintar(Lienzo l) => l.Fondo = "azul";

struct Color(byte r, byte g, byte b) { public byte R = r, G = g, B = b; }
class Lienzo { public string Fondo = ""; }
