Opcion<string>[] apodos = [new Algo<string>("Ada"), new Nada()];
foreach (var o in apodos)
{
    string texto = o switch
    {
        Algo<string> a => $"Apodo: {a.Valor}",
        Nada => "Sin apodo",
        null => "(vacío)",
    };
    Console.WriteLine(texto);
}

record Algo<T>(T Valor);
record Nada;
union Opcion<T>(Algo<T>, Nada);
