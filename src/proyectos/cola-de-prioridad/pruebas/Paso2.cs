static class Paso2
{
    // Revisa que ningún padre sea mayor que su hijo.
    public static void EsMonticulo<T>(ColaDePrioridad<T> c, string que) where T : IComparable<T>
    {
        var d = c.Monticulo;
        for (int i = 1; i < d.Count; i++)
            Afirmar.Verdadero(d[(i - 1) / 2].CompareTo(d[i]) <= 0,
                $"{que}: el padre {d[(i - 1) / 2]} (posición {(i - 1) / 2}) es mayor que su hijo {d[i]} (posición {i}). Montículo: [{string.Join(", ", d)}]");
    }

    [Prueba("El menor queda en la posición 0")]
    static void Raiz()
    {
        var c = new ColaDePrioridad<int>();
        foreach (var n in new[] { 5, 3, 8, 1 }) c.Encolar(n);
        Afirmar.Igual(1, c.Monticulo[0], "Monticulo[0] después de encolar 5, 3, 8, 1");
    }

    [Prueba("Cada padre es menor o igual que sus hijos")]
    static void Propiedad()
    {
        var c = new ColaDePrioridad<int>();
        foreach (var n in new[] { 9, 4, 7, 1, 8, 2, 6, 3, 5 }) { c.Encolar(n); EsMonticulo(c, $"después de encolar {n}"); }
    }

    [Prueba("Funciona con repetidos")]
    static void Repetidos()
    {
        var c = new ColaDePrioridad<int>();
        foreach (var n in new[] { 3, 1, 3, 1, 2 }) c.Encolar(n);
        EsMonticulo(c, "con 3, 1, 3, 1, 2");
        Afirmar.Igual(1, c.Mirar());
    }
}
