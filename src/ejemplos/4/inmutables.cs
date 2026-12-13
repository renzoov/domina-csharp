using System.Collections.Frozen;
using System.Collections.Immutable;

ImmutableList<int> original = [1, 2, 3];
ImmutableList<int> otra = original.Add(4);
Console.WriteLine($"{original.Count} {otra.Count}");

IReadOnlyList<string> soloLectura = new List<string> { "a", "b" }.AsReadOnly();
Console.WriteLine(soloLectura[1]);

FrozenDictionary<string, int> codigos = new Dictionary<string, int>
{
    ["PE"] = 51, ["MX"] = 52, ["AR"] = 54,
}.ToFrozenDictionary();
Console.WriteLine(codigos["MX"]);
