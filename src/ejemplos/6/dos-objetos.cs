var a = new Contador();
var b = new Contador();
a.Sumar(); a.Sumar(); a.Sumar();
b.Sumar();
Console.WriteLine($"a: {a.Valor}, b: {b.Valor}");

var c = a;          // no es otro objeto: es otra flecha al mismo
c.Sumar();
Console.WriteLine($"a: {a.Valor}, c: {c.Valor}");

class Contador
{
    public int Valor;
    public void Sumar() => Valor++;
}
