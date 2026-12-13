Resultado<int> a = Dividir(10, 2);
Resultado<int> b = Dividir(1, 0);
foreach (var r in new[] { a, b })
{
    Console.WriteLine(r switch
    {
        Ok<int> ok => $"Resultado: {ok.Valor}",
        Error e => $"Error: {e.Mensaje}",
        null => "vacío",
    });
}
Console.WriteLine(a.ValorO(-1) + b.ValorO(-1));

Resultado<int> Dividir(int x, int y) =>
    y == 0 ? new Error("división por cero") : new Ok<int>(x / y);

record Ok<T>(T Valor);
record Error(string Mensaje);

union Resultado<T>(Ok<T>, Error)
{
    public T ValorO(T porDefecto) => Value is Ok<T> ok ? ok.Valor : porDefecto;
}
