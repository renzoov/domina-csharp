static class Paso5
{
    static readonly List<Producto> P = [new(1, "Taza", 5m), new(2, "Termo", 60m), new(3, "Café", 10m), new(4, "Linterna", 35m)];

    [Prueba("Encuentra los que no se vendieron, en orden alfabético")]
    static void Encuentra() => Afirmar.SecuenciaIgual(["Linterna", "Termo"],
        Analisis.SinVentas([new(new(2026, 1, 1), 1, 1, 1), new(new(2026, 1, 2), 1, 3, 1)], P));

    [Prueba("Si todo se vendió, lista vacía")]
    static void Todo() => Afirmar.Igual(0, Analisis.SinVentas(
        [new(new(2026, 1, 1), 1, 1, 1), new(new(2026, 1, 1), 1, 2, 1), new(new(2026, 1, 1), 1, 3, 1), new(new(2026, 1, 1), 1, 4, 1)], P).Count);

    [Prueba("Sin ventas, son todos")]
    static void Ninguna() => Afirmar.Igual(4, Analisis.SinVentas([], P).Count);
}
