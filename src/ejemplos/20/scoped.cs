Span<int> numeros = [5, 3, 8];
Console.WriteLine(Mayor(numeros));

static int Mayor(scoped ReadOnlySpan<int> xs)   // promete no guardar ni devolver xs
{
    int m = int.MinValue;
    foreach (int x in xs) m = Math.Max(m, x);
    return m;
}

static Span<int> Devolver()
{
    Span<int> local = stackalloc int[3];
    return local;     // error: la memoria de la pila desaparece al salir
}
