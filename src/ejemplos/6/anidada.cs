var lista = new ListaEnlazada();
lista.Agregar("a");
lista.Agregar("b");
lista.Agregar("c");
lista.Imprimir();

class ListaEnlazada
{
    private Nodo? primero;

    public void Agregar(string valor)
    {
        var nuevo = new Nodo(valor);
        if (primero is null) { primero = nuevo; return; }
        var actual = primero;
        while (actual.Siguiente is not null) actual = actual.Siguiente;
        actual.Siguiente = nuevo;
    }

    public void Imprimir()
    {
        for (var n = primero; n is not null; n = n.Siguiente)
            Console.Write($"{n.Valor} → ");
        Console.WriteLine("fin");
    }

    // Solo ListaEnlazada la conoce
    private class Nodo(string valor)
    {
        public string Valor { get; } = valor;
        public Nodo? Siguiente { get; set; }
    }
}
