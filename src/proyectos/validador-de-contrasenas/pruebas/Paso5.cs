static class Paso5
{
    [Prueba("Una buena no lanza nada")]
    static void Buena() => Validador.Exigir("Segura2026");

    [Prueba("Una mala lanza ClaveInvalidaException")]
    static void Mala() => Afirmar.Lanza<ClaveInvalidaException>(() => Validador.Exigir("abc"), "Exigir(\"abc\")");

    [Prueba("La excepción trae los motivos")]
    static void Motivos()
    {
        var ex = Afirmar.Lanza<ClaveInvalidaException>(() => Validador.Exigir("abcdefgh"));
        Afirmar.SecuenciaIgual(["No tiene mayúsculas", "No tiene números"], ex.Motivos, "ex.Motivos");
    }

    [Prueba("El mensaje es la explicación")]
    static void Mensaje() => Afirmar.Igual("No sirve: no tiene números.", Afirmar.Lanza<ClaveInvalidaException>(() => Validador.Exigir("SinNumeros")).Message, "ex.Message");

    [Prueba("Con null lanza ArgumentNullException")]
    static void Nula() => Afirmar.Lanza<ArgumentNullException>(() => Validador.Exigir(null), "Exigir(null)");
}
