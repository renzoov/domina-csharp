// Paso 1: agrega la restricción que permite comparar dos T.
public class ColaDePrioridad<T>
{
    // El montículo: el padre de i está en (i - 1) / 2; sus hijos, en 2i + 1 y 2i + 2.
    private readonly List<T> _datos = [];

    // Para mirar por dentro (las pruebas lo usan); desde afuera no se puede cambiar.
    public IReadOnlyList<T> Monticulo => _datos;

    public int Cantidad => throw new NotImplementedException();
    public bool EstaVacia => throw new NotImplementedException();

    // Pasos 1 y 2
    public void Encolar(T item)
    {
        throw new NotImplementedException();
    }

    // Paso 1: el menor, sin sacarlo.
    public T Mirar()
    {
        throw new NotImplementedException();
    }

    // Paso 3: saca el menor.
    public T Desencolar()
    {
        throw new NotImplementedException();
    }

    // Paso 2
    private void Subir(int i)
    {
        throw new NotImplementedException();
    }

    // Paso 3
    private void Bajar(int i)
    {
        throw new NotImplementedException();
    }
}
