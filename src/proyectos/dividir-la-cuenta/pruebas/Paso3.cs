static class Paso3
{
    [Prueba("100 entre 3 da 33.34, 33.33 y 33.33")]
    static void CienEntreTres() => Afirmar.SecuenciaIgual([33.34m, 33.33m, 33.33m], Cuenta.Dividir(100m, 3), "Dividir(100, 3)");

    [Prueba("110 entre 3 suma exactamente 110.00")]
    static void SumaExacta() => Afirmar.Igual(110m, Cuenta.Dividir(110m, 3).Sum(), "la suma de Dividir(110, 3)");

    [Prueba("Los centavos de más van a los primeros")]
    static void Primeros() => Afirmar.SecuenciaIgual([0.34m, 0.34m, 0.33m, 0.33m, 0.33m, 0.33m], Cuenta.Dividir(2.00m, 6), "Dividir(2.00, 6)");

    [Prueba("Nadie paga más de un centavo que otro")]
    static void Parejo()
    {
        var partes = Cuenta.Dividir(1000m, 7);
        Afirmar.Verdadero(partes.Max() - partes.Min() <= 0.01m, $"Dividir(1000, 7) dio {string.Join(", ", partes)}");
        Afirmar.Igual(1000m, partes.Sum(), "la suma de Dividir(1000, 7)");
    }
}
