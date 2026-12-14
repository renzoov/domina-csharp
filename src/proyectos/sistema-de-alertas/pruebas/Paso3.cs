static class Paso3
{
    [Prueba("Usar los niveles no lanza")]
    static void NoLanza()
    {
        var niveles = Condiciones.Niveles([10, 20, 30]);
        foreach (var n in niveles) n(new("x", 0));
    }

    [Prueba("Cada nivel usa su propio límite")]
    static void Propio() => Afirmar.SecuenciaIgual([true, true, false],
        Condiciones.Niveles([10, 20, 30]).Select(n => n(new("x", 25))), "los tres niveles con 25");

    [Prueba("Devuelve un nivel por límite")]
    static void Cuantos() => Afirmar.Igual(4, Condiciones.Niveles([1, 2, 3, 4]).Count);
}
