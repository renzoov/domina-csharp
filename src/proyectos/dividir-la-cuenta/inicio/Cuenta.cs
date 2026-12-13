// Las cuentas de la mesa. Completa cada método en su paso: las pruebas los llaman directamente.
public static class Cuenta
{
    // Paso 1: el porcentaje del total, redondeado a centavos (los medios centavos, hacia arriba).
    public static decimal Propina(decimal total, int porcentaje)
    {
        throw new NotImplementedException();
    }

    // Pasos 2 y 3: lo que paga cada uno, sin perder ni un centavo.
    public static decimal[] Dividir(decimal total, int personas)
    {
        throw new NotImplementedException();
    }

    // Paso 4: la propina, el total y lo que paga el que más paga.
    public static (decimal Propina, decimal Total, decimal PorPersona) Resumen(decimal consumo, int porcentaje, int personas)
    {
        throw new NotImplementedException();
    }

    // Paso 5: cada uno paga lo que consumió, más su propina.
    public static Dictionary<string, decimal> PorConsumo(Dictionary<string, decimal> consumos, int porcentaje)
    {
        throw new NotImplementedException();
    }
}
