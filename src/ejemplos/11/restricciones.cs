Console.WriteLine(Mayor(3, 9));
Console.WriteLine(Mayor("pera", "manzana"));
Console.WriteLine(Mayor(new DateTime(2002, 2, 13), new DateTime(2026, 11, 10)).Year);

var repo = new Repositorio<Cliente>();
repo.Agregar(new Cliente { Id = 1, Nombre = "Ada" });
Console.WriteLine(repo.Buscar(1)?.Nombre);
Console.WriteLine(Crear<Cliente>().Nombre == "");

T Mayor<T>(T a, T b) where T : IComparable<T> => a.CompareTo(b) >= 0 ? a : b;

T Crear<T>() where T : new() => new T();

interface IEntidad { int Id { get; } }

class Cliente : IEntidad
{
    public int Id { get; init; }
    public string Nombre { get; init; } = "";
}

class Repositorio<T> where T : class, IEntidad
{
    private readonly Dictionary<int, T> datos = [];
    public void Agregar(T entidad) => datos[entidad.Id] = entidad;
    public T? Buscar(int id) => datos.GetValueOrDefault(id);
}
