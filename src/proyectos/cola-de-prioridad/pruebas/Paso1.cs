static class Paso1
{
    [Prueba("T tiene la restricción IComparable<T>")]
    static void Restriccion()
    {
        var t = typeof(ColaDePrioridad<>).GetGenericArguments()[0];
        Afirmar.Verdadero(t.GetGenericParameterConstraints().Any(r => r.IsGenericType && r.GetGenericTypeDefinition() == typeof(IComparable<>)),
            "ColaDePrioridad<T> todavía no tiene «where T : IComparable<T>»");
    }

    [Prueba("Cuenta lo que se encola")]
    static void Cuenta()
    {
        var c = new ColaDePrioridad<int>();
        Afirmar.Verdadero(c.EstaVacia, "una cola nueva no está vacía");
        c.Encolar(4); c.Encolar(2);
        Afirmar.Igual(2, c.Cantidad, "Cantidad después de encolar dos");
        Afirmar.Falso(c.EstaVacia, "EstaVacia dio true con dos elementos");
    }

    [Prueba("Mirar devuelve el menor, sin sacarlo")]
    static void Mira()
    {
        var c = new ColaDePrioridad<int>();
        foreach (var n in new[] { 5, 3, 8, 1, 9 }) c.Encolar(n);
        Afirmar.Igual(1, c.Mirar(), "Mirar() con 5, 3, 8, 1, 9");
        Afirmar.Igual(5, c.Cantidad, "Cantidad después de Mirar");
    }

    [Prueba("Mirar una cola vacía lanza InvalidOperationException")]
    static void Vacia() => Afirmar.Lanza<InvalidOperationException>(() => new ColaDePrioridad<int>().Mirar());
}
