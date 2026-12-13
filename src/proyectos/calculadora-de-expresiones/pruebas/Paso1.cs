static class Paso1
{
    static object?[] Valores(string texto) => Lexico.Partir(texto).Select(t => t.Value).ToArray();

    [Prueba("Parte «2+3» en número, operador y número")]
    static void Simple() => Afirmar.SecuenciaIgual([new Numero(2), new Operador('+'), new Numero(3)], Valores("2+3"));

    [Prueba("Salta los espacios y lee números de varias cifras")]
    static void Espacios() => Afirmar.SecuenciaIgual([new Numero(12), new Operador('*'), new Numero(305)], Valores("  12 *  305 "));

    [Prueba("Lee decimales con punto")]
    static void Decimales() => Afirmar.SecuenciaIgual([new Numero(3.5)], Valores("3.5"));

    [Prueba("Reconoce los paréntesis")]
    static void Parentesis() => Afirmar.SecuenciaIgual(
        [new Parentesis(true), new Numero(1), new Operador('-'), new Numero(2), new Parentesis(false), new Operador('/'), new Numero(4)], Valores("(1 - 2) / 4"));

    [Prueba("Un carácter desconocido lanza FormatException")]
    static void Raro() => Afirmar.Igual("Carácter inesperado: x", Afirmar.Lanza<FormatException>(() => Lexico.Partir("2 x 3")).Message, "el mensaje");
}
