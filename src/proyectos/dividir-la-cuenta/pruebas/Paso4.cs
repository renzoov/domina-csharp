static class Paso4
{
    [Prueba("Con 100, 10 % y 3 personas: propina 10.00")]
    static void Propina() => Afirmar.Igual(10m, Cuenta.Resumen(100m, 10, 3).Propina, "Resumen(100, 10, 3).Propina");

    [Prueba("El total incluye la propina")]
    static void Total() => Afirmar.Igual(110m, Cuenta.Resumen(100m, 10, 3).Total, "Resumen(100, 10, 3).Total");

    [Prueba("PorPersona es lo que paga el que más paga")]
    static void PorPersona() => Afirmar.Igual(36.67m, Cuenta.Resumen(100m, 10, 3).PorPersona, "Resumen(100, 10, 3).PorPersona");
}
