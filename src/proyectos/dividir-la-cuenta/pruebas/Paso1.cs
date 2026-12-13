static class Paso1
{
    [Prueba("El 10 % de 100 es 10")]
    static void Diez() => Afirmar.Igual(10m, Cuenta.Propina(100m, 10), "Propina(100, 10)");

    [Prueba("Redondea a centavos")]
    static void Centavos() => Afirmar.Igual(4.67m, Cuenta.Propina(46.70m, 10), "Propina(46.70, 10)");

    [Prueba("El medio centavo va hacia arriba")]
    static void Medio() => Afirmar.Igual(13.13m, Cuenta.Propina(87.50m, 15), "Propina(87.50, 15), que da 13.125");

    [Prueba("Sin propina es 0")]
    static void Cero() => Afirmar.Igual(0m, Cuenta.Propina(50m, 0), "Propina(50, 0)");
}
