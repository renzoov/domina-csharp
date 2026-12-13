using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;

unsafe
{
    Assembly propio = typeof(Pedido).Assembly;
    if (!propio.TryGetRawMetadata(out byte* blob, out int largo)) return;
    var md = new MetadataReader(blob, largo);

    Console.WriteLine($"Metadatos: {largo} bytes");
    Console.WriteLine($"Ensamblado: {md.GetString(md.GetAssemblyDefinition().Name)}");

    Console.WriteLine("Tipos definidos (TypeDef):");
    foreach (var h in md.TypeDefinitions)
    {
        var t = md.GetTypeDefinition(h);
        string nombre = md.GetString(t.Name);
        if (nombre.Contains('<')) continue;   // los generados por el compilador, para no llenar la salida
        var metodos = t.GetMethods().Select(m => md.GetString(md.GetMethodDefinition(m).Name));
        Console.WriteLine($"  {nombre}: {string.Join(", ", metodos)}");
    }

    Console.WriteLine("Ensamblados que usa (AssemblyRef):");
    foreach (var h in md.AssemblyReferences)
    {
        var r = md.GetAssemblyReference(h);
        Console.WriteLine($"  {md.GetString(r.Name)} {r.Version}");
    }

    Console.WriteLine("Strings del código (#US):");
    var us = MetadataTokens.UserStringHandle(1);
    while (!us.IsNil && md.GetUserString(us) is { Length: > 0 } texto)
    {
        if (texto.Trim().Length > 2) Console.WriteLine($"  «{texto}»");   // omite los separadores cortos
        us = md.GetNextHandle(us);
    }
}

Console.WriteLine(new Pedido(7).Describir());

class Pedido(int numero)
{
    public string Describir() => "Pedido número " + numero;
}
