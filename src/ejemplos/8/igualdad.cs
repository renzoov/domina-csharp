string s1 = "hola";
string s2 = string.Concat("ho", "la");
Console.WriteLine(s1 == s2);
Console.WriteLine(ReferenceEquals(s1, s2));

var c1 = new Caja(5);
var c2 = new Caja(5);
Console.WriteLine(c1 == c2);
Console.WriteLine(c1.Equals(c2));

var r1 = new CajaRecord(5);
var r2 = new CajaRecord(5);
Console.WriteLine(r1 == r2);

Console.WriteLine(string.Equals("Árbol", "árbol", StringComparison.OrdinalIgnoreCase));
Console.WriteLine(0.1 + 0.2 == 0.3);
Console.WriteLine(Math.Abs(0.1 + 0.2 - 0.3) < 1e-9);

class Caja(int valor) { public int Valor = valor; }
record CajaRecord(int Valor);
