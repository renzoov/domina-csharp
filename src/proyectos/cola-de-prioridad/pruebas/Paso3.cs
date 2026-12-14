static class Paso3
{
    [Prueba("Desencolar saca de menor a mayor")]
    static void Ordena()
    {
        var c = new ColaDePrioridad<int>();
        foreach (var n in new[] { 5, 3, 8, 1, 9, 2, 7 }) c.Encolar(n);
        List<int> salieron = [];
        while (!c.EstaVacia) salieron.Add(c.Desencolar());
        Afirmar.SecuenciaIgual([1, 2, 3, 5, 7, 8, 9], salieron);
    }

    [Prueba("Después de sacar, sigue siendo un montículo")]
    static void SigueMonticulo()
    {
        var c = new ColaDePrioridad<int>();
        foreach (var n in new[] { 10, 4, 15, 20, 0, 8, 3, 12, 7 }) c.Encolar(n);
        for (int i = 0; i < 5; i++) { var sale = c.Desencolar(); Paso2.EsMonticulo(c, $"después de sacar {sale}"); }
        Afirmar.Igual(4, c.Cantidad, "quedan");
    }

    [Prueba("Encolar y sacar mezclados")]
    static void Mezclado()
    {
        var c = new ColaDePrioridad<int>();
        c.Encolar(5); c.Encolar(2);
        Afirmar.Igual(2, c.Desencolar(), "primero");
        c.Encolar(1); c.Encolar(9);
        Afirmar.Igual(1, c.Desencolar(), "segundo");
        Afirmar.Igual(5, c.Desencolar(), "tercero");
    }

    [Prueba("Desencolar una cola vacía lanza InvalidOperationException")]
    static void Vacia()
    {
        var c = new ColaDePrioridad<int>();
        c.Encolar(1); c.Desencolar();
        Afirmar.Lanza<InvalidOperationException>(() => c.Desencolar());
    }
}
