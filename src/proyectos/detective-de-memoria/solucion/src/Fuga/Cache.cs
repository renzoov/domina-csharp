namespace Fuga;

public sealed class Cache<TClave, TValor>(int capacidad) where TClave : notnull
{
    // La lista va del más reciente al más viejo; el diccionario encuentra el nodo de cada clave.
    private readonly Dictionary<TClave, LinkedListNode<(TClave Clave, TValor Valor)>> _nodos = new();
    private readonly LinkedList<(TClave Clave, TValor Valor)> _orden = new();

    public int Capacidad => capacidad;
    public int Count => _nodos.Count;

    public TValor Obtener(TClave clave, Func<TValor> crear)
    {
        if (_nodos.TryGetValue(clave, out var nodo))
        {
            _orden.Remove(nodo);
            _orden.AddFirst(nodo);
            return nodo.Value.Valor;
        }

        if (_nodos.Count == capacidad)
        {
            var viejo = _orden.Last!;
            _orden.RemoveLast();
            _nodos.Remove(viejo.Value.Clave);
        }
        var valor = crear();
        _nodos[clave] = _orden.AddFirst((clave, valor));
        return valor;
    }
}
