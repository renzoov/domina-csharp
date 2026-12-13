// Usa una pila para escribir las palabras de la frase en orden inverso.
string frase = "C# hasta el último transistor";
var pila = new Stack<string>();
foreach (string p in frase.Split(' '))
    pila.Push(p);
Console.WriteLine(string.Join(" ", pila));
