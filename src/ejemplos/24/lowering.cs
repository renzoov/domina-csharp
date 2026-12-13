using System.Reflection;

int factor = 3;
Func<int, int> multiplicar = x => x * factor;      // closure: captura factor
Console.WriteLine(multiplicar(5));
Console.WriteLine(string.Join(",", Pares(6)));      // iterador
Console.WriteLine(await EsperarAsync());            // async

Console.WriteLine("Tipos que el compilador agregó dentro de Program:");
foreach (var t in typeof(Program).GetNestedTypes(BindingFlags.NonPublic).OrderBy(t => t.Name))
{
    var campos = t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Select(f => f.Name);
    var interfaces = t.GetInterfaces().Select(i => i.Name).Where(n => !n.StartsWith("IDisposable") && n != "IEnumerator");
    Console.WriteLine($"  {t.Name}");
    Console.WriteLine($"    campos: {string.Join(", ", campos)}");
    if (interfaces.Any()) Console.WriteLine($"    implementa: {string.Join(", ", interfaces)}");
}

static IEnumerable<int> Pares(int hasta)
{
    for (int i = 0; i <= hasta; i += 2) yield return i;
}

static async Task<string> EsperarAsync()
{
    await Task.Delay(10);
    return "listo";
}
