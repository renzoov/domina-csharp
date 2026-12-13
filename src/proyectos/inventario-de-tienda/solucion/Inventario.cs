public class Inventario
{
    private readonly Dictionary<string, Producto> _productos = [];
    private readonly Dictionary<string, Existencia> _stock = [];
    private readonly List<Movimiento> _historial = [];

    public void Registrar(Producto producto)
    {
        _productos[producto.Codigo] = producto;
        _stock[producto.Codigo] = new Existencia();
    }

    public int Cantidad(string codigo) => _stock.TryGetValue(codigo, out var e) ? e.Cantidad : 0;

    public void Rebajar(string codigo, int porcentaje)
    {
        var p = _productos[codigo];
        _productos[codigo] = p with { Precio = Math.Round(p.Precio * (100 - porcentaje) / 100, 2) };
    }

    public void Entrada(string codigo, int cantidad)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cantidad);
        var existencia = _stock[codigo];
        existencia.Cantidad += cantidad;
        _stock[codigo] = existencia;
        _historial.Add(new Movimiento(codigo, TipoMovimiento.Entrada, cantidad));
    }

    public void Salida(string codigo, int cantidad)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cantidad);
        var existencia = _stock[codigo];
        if (existencia.Cantidad < cantidad) throw new InvalidOperationException($"Solo hay {existencia.Cantidad} de {codigo}");
        existencia.Cantidad -= cantidad;
        _stock[codigo] = existencia;
        _historial.Add(new Movimiento(codigo, TipoMovimiento.Salida, cantidad));
    }

    public Producto? Buscar(string codigo) => _productos.GetValueOrDefault(codigo);

    public string Describir(string codigo) =>
        Buscar(codigo) is { } p ? $"{p.Nombre} · {p.Precio:0.00} · {Cantidad(codigo)} en stock" : $"No existe el producto {codigo}";

    public IReadOnlyList<Movimiento> Historial => _historial.AsReadOnly();

    public decimal ValorTotal() => _productos.Values.Sum(p => p.Precio * Cantidad(p.Codigo));
}
