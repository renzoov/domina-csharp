int[] numeros = [10, 20, 30, 40, 50, 60];

Span<int> medio = numeros.AsSpan(2, 3);    // una ventana sobre el arreglo, sin copiar
medio[0] = 99;                              // modifica el arreglo original
Console.WriteLine(string.Join(", ", numeros));

Console.WriteLine(Sumar(numeros));          // un arreglo entero
Console.WriteLine(Sumar(medio));            // una parte
Console.WriteLine(Sumar([1, 2, 3]));        // un literal

Span<int> enPila = stackalloc int[4];       // memoria de la pila
enPila.Fill(7);
Console.WriteLine(Sumar(enPila));

static int Sumar(ReadOnlySpan<int> xs)
{
    int total = 0;
    foreach (int x in xs) total += x;
    return total;
}
