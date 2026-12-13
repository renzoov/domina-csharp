Imprimir("C#", "F#", "VB");
Imprimir();

void Imprimir(params ReadOnlySpan<string> lenguajes)
{
    Console.WriteLine($"{lenguajes.Length} lenguajes: {string.Join(", ", lenguajes)}");
}
