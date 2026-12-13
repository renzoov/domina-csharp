foreach (var entrada in new[] { "25", "abc", "-3", "200" })
{
    var r = Parsear(entrada).Luego(Validar).Map(e => e * 12);
    Console.WriteLine(r switch
    {
        Ok<int> ok => $"{entrada}: {ok.Valor} meses",
        Error e => $"{entrada}: error, {e.Mensaje}",
        null => "?",
    });
}

Resultado<int> Parsear(string s) =>
    int.TryParse(s, out int n) ? new Ok<int>(n) : new Error("no es un número");

Resultado<int> Validar(int edad) =>
    edad is >= 0 and <= 150 ? new Ok<int>(edad) : new Error($"edad fuera de rango ({edad})");

record Ok<T>(T Valor);
record Error(string Mensaje);

union Resultado<T>(Ok<T>, Error)
{
    public Resultado<U> Map<U>(Func<T, U> f) => Value switch
    {
        Ok<T> ok => new Ok<U>(f(ok.Valor)),
        Error e => e,
        _ => new Error("vacío"),
    };

    public Resultado<U> Luego<U>(Func<T, Resultado<U>> f) => Value switch
    {
        Ok<T> ok => f(ok.Valor),
        Error e => e,
        _ => new Error("vacío"),
    };
}
