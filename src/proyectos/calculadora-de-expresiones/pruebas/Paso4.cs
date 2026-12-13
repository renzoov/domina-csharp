static class Paso4
{
    [Prueba("Los paréntesis cambian el orden")]
    static void Parentesis() => Afirmar.Igual(11.0, Calculadora.Evaluar("2 + 3 * (4 - 1)"), "2 + 3 * (4 - 1)");

    [Prueba("Paréntesis dentro de paréntesis")]
    static void Anidados() => Afirmar.Igual(20.0, Calculadora.Evaluar("((1 + 1) * (3 + 2)) * 2"));

    [Prueba("El signo menos delante de un número o un paréntesis")]
    static void Menos()
    {
        Afirmar.Igual(2.0, Calculadora.Evaluar("-3 + 5"), "-3 + 5");
        Afirmar.Igual(-4.0, Calculadora.Evaluar("2 * -(1 + 1)"), "2 * -(1 + 1)");
    }

    [Prueba("Un paréntesis sin cerrar lanza FormatException")]
    static void SinCerrar() => Afirmar.Igual("Falta cerrar un paréntesis", Afirmar.Lanza<FormatException>(() => Calculadora.Evaluar("3 * (2 + 1")).Message, "el mensaje");
}
