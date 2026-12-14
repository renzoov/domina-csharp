using Inspeccion;

if (args is not [var ruta, .. var resto])
{
    Console.WriteLine("""
        Uso: Inspector <archivo.dll> [tipos | il <Tipo.Metodo> | aot]
        """);
    return 1;
}

using var inspector = new Inspector(ruta);
switch (resto)
{
    case []:
        Console.WriteLine($"{inspector.Nombre} {inspector.Version}");
        Console.WriteLine($"Usa: {string.Join(", ", inspector.Referencias)}");
        Console.WriteLine($"{inspector.Tipos().Count} tipos");
        break;
    case ["tipos"]:
        foreach (var t in inspector.Tipos())
        {
            Console.WriteLine($"{t.Clase} {t.Nombre}");
            foreach (var m in t.Metodos) Console.WriteLine($"    {m.Nombre} · {m.TamanoIL} bytes de IL");
        }
        break;
    case ["il", var cual] when cual.LastIndexOf('.') is > 0 and var punto:
        foreach (var i in inspector.IL(cual[..punto], cual[(punto + 1)..])) Console.WriteLine(i);
        break;
    case ["aot"]:
        var avisos = inspector.ProblemasParaAot();
        if (avisos.Count == 0) Console.WriteLine("Nada que Native AOT no pueda ver.");
        foreach (var a in avisos) Console.WriteLine($"{a.Metodo} llama a {a.Llama}");
        break;
    default:
        Console.WriteLine("No entendí el pedido. Opciones: tipos, il <Tipo.Metodo>, aot");
        return 1;
}
return 0;
