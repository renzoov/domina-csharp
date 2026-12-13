var lista = new List<Contador> { new() };
var c = lista[0];
c.Valor++;
Incrementar(c);
Console.WriteLine($"{lista[0].Valor} {c.Valor}");

var r1 = new Etiqueta("rojo");
var r2 = r1 with { Texto = "azul" };
Console.WriteLine($"{r1.Texto} {r2.Texto} {r1 == new Etiqueta("rojo")}");

Etiqueta? sin = null;
Console.WriteLine(sin?.Texto.Length ?? -1);

void Incrementar(Contador x) => x.Valor++;

struct Contador { public int Valor; }
record Etiqueta(string Texto);
