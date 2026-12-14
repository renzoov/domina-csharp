using System.Runtime.InteropServices;

int[] puntos = [40, 95, 70];

ref int mayor = ref Mayor(puntos);   // no es una copia: es el lugar dentro del arreglo
mayor += 5;
Console.WriteLine(string.Join(", ", puntos));

// Con un struct, la diferencia se ve todavía más.
Punto[] camino = [new(0, 0), new(1, 1)];
var copia = camino[0];
copia.X = 99;                        // cambia la copia
ref var original = ref camino[1];
original.X = 99;                     // cambia el que está en el arreglo
Console.WriteLine($"{camino[0].X}, {camino[1].X}");

// .NET usa lo mismo: contar palabras buscando cada clave una sola vez.
var cuenta = new Dictionary<string, int>();
foreach (var palabra in "el sol y el mar y el cielo".Split(' '))
    CollectionsMarshal.GetValueRefOrAddDefault(cuenta, palabra, out _)++;
Console.WriteLine(string.Join(", ", cuenta.Select(kv => $"{kv.Key}={kv.Value}")));

static ref int Mayor(int[] numeros)
{
    int i = 0;
    for (int j = 1; j < numeros.Length; j++)
        if (numeros[j] > numeros[i]) i = j;
    return ref numeros[i];
}

struct Punto(int x, int y)
{
    public int X = x;
    public int Y = y;
}
