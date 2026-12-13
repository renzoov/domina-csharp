static class Paso5
{
    [Prueba("80 céntimos son 50, 20 y 10")]
    static void Ochenta() => Afirmar.SecuenciaIgual([50, 20, 10], Maquina.Vuelto(80), "Vuelto(80)");

    [Prueba("Usa las monedas más grandes primero")]
    static void Grandes() => Afirmar.SecuenciaIgual([200, 100, 50, 20], Maquina.Vuelto(370), "Vuelto(370)");

    [Prueba("Sin vuelto, ninguna moneda")]
    static void Cero() => Afirmar.Igual(0, Maquina.Vuelto(0).Length, "monedas de Vuelto(0)");

    [Prueba("Describe una lista vacía y una moneda sola")]
    static void Cortas()
    {
        Afirmar.Igual("Sin vuelto", Maquina.DescribirVuelto([]));
        Afirmar.Igual("Una moneda de 0.50", Maquina.DescribirVuelto([50]));
    }

    [Prueba("Describe varias monedas: cuántas, la mayor y la menor")]
    static void Varias()
    {
        Afirmar.Igual("3 monedas, de 0.50 a 0.10", Maquina.DescribirVuelto([50, 20, 10]));
        Afirmar.Igual("2 monedas, de 2.00 a 1.00", Maquina.DescribirVuelto([200, 100]));
    }
}
