var usuarios = new Dictionary<int, Usuario>
{
    [1] = new("Ada", new Direccion("Lima")),
    [2] = new("Grace", null),
};

foreach (int id in new[] { 1, 2, 3 })
{
    string ciudad = Buscar(id)
        .Luego<Direccion>(u => u.Direccion is { } d ? new Algo<Direccion>(d) : new Nada())
        .Map(d => d.Ciudad)
        .ValorO("(desconocida)");
    Console.WriteLine($"usuario {id}: {ciudad}");
}

Opcion<Usuario> Buscar(int id) =>
    usuarios.TryGetValue(id, out var u) ? new Algo<Usuario>(u) : new Nada();

record Usuario(string Nombre, Direccion? Direccion);
record Direccion(string Ciudad);
record Algo<T>(T Valor);
record Nada;

union Opcion<T>(Algo<T>, Nada)
{
    public Opcion<U> Map<U>(Func<T, U> f) => Value is Algo<T> a ? new Algo<U>(f(a.Valor)) : new Nada();
    public Opcion<U> Luego<U>(Func<T, Opcion<U>> f) => Value is Algo<T> a ? f(a.Valor) : new Nada();
    public T ValorO(T porDefecto) => Value is Algo<T> a ? a.Valor : porDefecto;
}
