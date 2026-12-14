static class Paso3
{
    static readonly List<Producto> P = [new(1, "Café", 10m), new(2, "Taza", 5m)];
    static readonly List<Venta> V =
    [
        new(new(2026, 6, 1), 1, 1, 1), new(new(2026, 2, 1), 1, 2, 2), new(new(2026, 6, 9), 2, 2, 4), new(new(2026, 2, 3), 2, 1, 3),
    ];

    [Prueba("Un total por cada mes con ventas")]
    static void Meses() => Afirmar.SecuenciaIgual([2, 6], Analisis.PorMes(V, P).Select(x => x.Mes), "los meses");

    [Prueba("Suma los importes de cada mes")]
    static void Totales() => Afirmar.SecuenciaIgual([40m, 30m], Analisis.PorMes(V, P).Select(x => x.Total), "los totales de febrero y junio");

    [Prueba("Sin ventas, lista vacía")]
    static void Vacia() => Afirmar.Igual(0, Analisis.PorMes([], P).Count);
}
