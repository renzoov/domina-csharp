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

    // Paso 2: guarda una copia con el precio rebajado.
    public void Rebajar(string codigo, int porcentaje)
    {
        throw new NotImplementedException();
    }

    // Paso 3: ¿por qué la cantidad no cambia?
    public void Entrada(string codigo, int cantidad)
    {
        var existencia = _stock[codigo];
        existencia.Cantidad += cantidad;
    }

    // Paso 3
    public void Salida(string codigo, int cantidad)
    {
        throw new NotImplementedException();
    }

    // Paso 4: el producto, o null si no existe.
    public Producto? Buscar(string codigo)
    {
        throw new NotImplementedException();
    }

    // Paso 4: «Café · 11.25 · 7 en stock» o «No existe el producto PAN-09».
    public string Describir(string codigo)
    {
        throw new NotImplementedException();
    }

    // Paso 5
    public IReadOnlyList<Movimiento> Historial => throw new NotImplementedException();

    // Paso 5: la suma de cantidad × precio.
    public decimal ValorTotal()
    {
        throw new NotImplementedException();
    }
}
