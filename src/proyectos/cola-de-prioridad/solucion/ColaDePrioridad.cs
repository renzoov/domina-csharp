public class ColaDePrioridad<T> where T : IComparable<T>
{
    private readonly List<T> _datos = [];

    public IReadOnlyList<T> Monticulo => _datos;

    public int Cantidad => _datos.Count;
    public bool EstaVacia => _datos.Count == 0;

    public void Encolar(T item)
    {
        _datos.Add(item);
        Subir(_datos.Count - 1);
    }

    public T Mirar() => EstaVacia ? throw new InvalidOperationException("La cola está vacía") : _datos[0];

    public T Desencolar()
    {
        var primero = Mirar();
        _datos[0] = _datos[^1];
        _datos.RemoveAt(_datos.Count - 1);
        if (_datos.Count > 0) Bajar(0);
        return primero;
    }

    private void Subir(int i)
    {
        while (i > 0)
        {
            int padre = (i - 1) / 2;
            if (_datos[i].CompareTo(_datos[padre]) >= 0) break;
            (_datos[i], _datos[padre]) = (_datos[padre], _datos[i]);
            i = padre;
        }
    }

    private void Bajar(int i)
    {
        while (true)
        {
            int menor = i;
            foreach (var hijo in new[] { 2 * i + 1, 2 * i + 2 })
                if (hijo < _datos.Count && _datos[hijo].CompareTo(_datos[menor]) < 0) menor = hijo;
            if (menor == i) return;
            (_datos[i], _datos[menor]) = (_datos[menor], _datos[i]);
            i = menor;
        }
    }
}
