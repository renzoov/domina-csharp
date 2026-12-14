static class Paso4
{
    static readonly List<Cliente> C = [new(1, "Ana"), new(2, "Beto"), new(3, "Caro"), new(4, "Dani")];
    static readonly List<Producto> P = [new(1, "Café", 10m), new(2, "Taza", 5m)];
    static readonly List<Venta> V =
    [
        new(new(2026, 1, 1), 2, 1, 3), new(new(2026, 1, 2), 1, 2, 2), new(new(2026, 1, 3), 3, 2, 6), new(new(2026, 1, 4), 1, 1, 1),
    ];

    [Prueba("Del que más gastó al que menos")]
    static void Orden() => Afirmar.SecuenciaIgual(["Beto", "Caro", "Ana"], Analisis.MejoresClientes(V, P, C, 10).Select(x => x.Nombre));

    [Prueba("Calcula lo que gastó cada uno")]
    static void Totales() => Afirmar.SecuenciaIgual([30m, 30m, 20m], Analisis.MejoresClientes(V, P, C, 10).Select(x => x.Total));

    [Prueba("Devuelve solo los que se piden")]
    static void Cuantos() => Afirmar.Igual(1, Analisis.MejoresClientes(V, P, C, 1).Count);

    [Prueba("Quien no compró nada no aparece")]
    static void SinCompras() => Afirmar.Falso(Analisis.MejoresClientes(V, P, C, 10).Any(x => x.Nombre == "Dani"), "Dani no compró nada y aparece");
}
