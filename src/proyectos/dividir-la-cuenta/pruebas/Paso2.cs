static class Paso2
{
    [Prueba("90 entre 3 da 30 a cada uno")]
    static void Tres() => Afirmar.SecuenciaIgual([30m, 30m, 30m], Cuenta.Dividir(90m, 3), "Dividir(90, 3)");

    [Prueba("Una sola persona paga todo")]
    static void Uno() => Afirmar.SecuenciaIgual([57.40m], Cuenta.Dividir(57.40m, 1), "Dividir(57.40, 1)");

    [Prueba("Devuelve una parte por persona")]
    static void Cantidad() => Afirmar.Igual(4, Cuenta.Dividir(100m, 4).Length, "partes de Dividir(100, 4)");

    [Prueba("Con 0 personas lanza ArgumentOutOfRangeException")]
    static void SinGente() => Afirmar.Lanza<ArgumentOutOfRangeException>(() => Cuenta.Dividir(100m, 0), "Dividir(100, 0)");
}
