static class Paso2
{
    static readonly List<Producto> P = [new(1, "Café", 25.50m), new(2, "Taza", 18m)];
    static readonly List<Venta> V = [new(new(2026, 1, 8), 1, 2, 3), new(new(2026, 1, 9), 2, 1, 2)];

    [Prueba("Una línea por venta, en el mismo orden")]
    static void Orden() => Afirmar.SecuenciaIgual(["Taza", "Café"], Analisis.Lineas(V, P).Select(l => l.Producto));

    [Prueba("El importe es cantidad × precio")]
    static void Importe() => Afirmar.SecuenciaIgual([54m, 51m], Analisis.Lineas(V, P).Select(l => l.Importe));

    [Prueba("Conserva la fecha")]
    static void Fecha() => Afirmar.Igual(new Linea(new(2026, 1, 8), "Taza", 54m), Analisis.Lineas(V, P)[0]);
}
