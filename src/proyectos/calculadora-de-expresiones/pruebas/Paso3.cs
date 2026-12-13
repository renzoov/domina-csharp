static class Paso3
{
    [Prueba("Un número solo")]
    static void Solo() => Afirmar.Igual(7.0, Calculadora.Evaluar("7"));

    [Prueba("La multiplicación va antes que la suma")]
    static void Precedencia() => Afirmar.Igual(14.0, Calculadora.Evaluar("2 + 3 * 4"), "2 + 3 * 4");

    [Prueba("Resta y divide de izquierda a derecha")]
    static void Izquierda()
    {
        Afirmar.Igual(3.0, Calculadora.Evaluar("10 - 4 - 3"), "10 - 4 - 3");
        Afirmar.Igual(1.0, Calculadora.Evaluar("8 / 4 / 2"), "8 / 4 / 2");
    }

    [Prueba("Mezcla de todo")]
    static void Mezcla() => Afirmar.Igual(9.5, Calculadora.Evaluar("1 + 2 * 3 + 10 / 4"), "1 + 2 * 3 + 10 / 4");

    [Prueba("Si falta un número, lanza FormatException")]
    static void Falta() => Afirmar.Lanza<FormatException>(() => Calculadora.Evaluar("2 +"), "Evaluar(\"2 +\")");
}
