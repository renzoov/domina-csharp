using System.Collections;

ArrayList numeros = new();
numeros.Add(10);
numeros.Add(20);
numeros.Add("treinta");      // compila: ArrayList acepta cualquier object

int suma = 0;
foreach (object o in numeros)
    suma += (int)o;          // al llegar al texto, falla al ejecutar
Console.WriteLine(suma);
