Contar(3);

void Contar(int n, int nivel = 0)
{
    string sangria = new(' ', nivel * 2);
    Console.WriteLine($"{sangria}entro con {n}");
    if (n > 0)
        Contar(n - 1, nivel + 1);
    Console.WriteLine($"{sangria}salgo de {n}");
}
