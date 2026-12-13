string a = "hola";
string b = a;
a += " mundo";          // crea un string nuevo; b sigue apuntando al viejo
Console.WriteLine(a);
Console.WriteLine(b);

string s = "casa";
string mayus = s.ToUpper();   // devuelve uno nuevo, s no cambia
Console.WriteLine($"{s} {mayus}");
