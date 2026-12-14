namespace Fuga;

// Tarea 4: guarda lo que cuesta crear. Con «capacidad» como máximo: cuando se llena, se va
// lo que hace más tiempo que nadie pide (LRU: least recently used).
public sealed class Cache<TClave, TValor>(int capacidad) where TClave : notnull
{
    // TODO: guarda todo para siempre.
    private readonly Dictionary<TClave, TValor> _datos = new();

    public int Capacidad => capacidad;
    public int Count => _datos.Count;

    public TValor Obtener(TClave clave, Func<TValor> crear)
    {
        if (!_datos.TryGetValue(clave, out var valor))
            _datos[clave] = valor = crear();
        return valor;
    }
}
