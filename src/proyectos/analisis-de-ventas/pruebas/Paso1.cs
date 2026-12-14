static class Paso1
{
    static readonly List<Venta> V = [new(new(2026, 2, 1), 1, 1, 3), new(new(2026, 2, 20), 2, 2, 4), new(new(2026, 5, 3), 1, 1, 10)];

    [Prueba("Suma las unidades del mes")]
    static void Suma() => Afirmar.Igual(7, Analisis.Unidades(V, 2), "unidades de febrero");

    [Prueba("No cuenta las de otros meses")]
    static void Otro() => Afirmar.Igual(10, Analisis.Unidades(V, 5), "unidades de mayo");

    [Prueba("Un mes sin ventas da 0")]
    static void Cero() => Afirmar.Igual(0, Analisis.Unidades(V, 12), "unidades de diciembre");
}
