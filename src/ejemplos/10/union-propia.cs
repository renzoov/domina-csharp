using System.Runtime.CompilerServices;

EnteroOBooleano[] valores = [5, true, 12];
foreach (var v in valores)
{
    if (v.TryGetValue(out int n)) Console.WriteLine($"entero {n}");
    else if (v.TryGetValue(out bool b)) Console.WriteLine($"booleano {b}");
}

Console.WriteLine(valores[0] switch
{
    int n => $"switch: entero {n}",
    bool b => $"switch: booleano {b}",
    null => "nada",
});

[Union]
public struct EnteroOBooleano : IUnion
{
    private readonly int entero;
    private readonly bool booleano;
    private readonly byte caso;   // 0 = vacío, 1 = int, 2 = bool

    public EnteroOBooleano(int valor) { entero = valor; caso = 1; }
    public EnteroOBooleano(bool valor) { booleano = valor; caso = 2; }

    public object? Value => caso switch { 1 => entero, 2 => booleano, _ => null };
    public bool HasValue => caso != 0;

    public bool TryGetValue(out int valor) { valor = entero; return caso == 1; }
    public bool TryGetValue(out bool valor) { valor = booleano; return caso == 2; }
}
