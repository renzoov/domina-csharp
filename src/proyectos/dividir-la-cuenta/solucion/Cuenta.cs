public static class Cuenta
{
    public static decimal Propina(decimal total, int porcentaje) =>
        Math.Round(total * porcentaje / 100m, 2, MidpointRounding.AwayFromZero);

    public static decimal[] Dividir(decimal total, int personas)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(personas, 1);
        long centavos = (long)(total * 100);
        var partes = new decimal[personas];
        for (int i = 0; i < personas; i++)
            partes[i] = (centavos / personas + (i < centavos % personas ? 1 : 0)) / 100m;
        return partes;
    }

    public static (decimal Propina, decimal Total, decimal PorPersona) Resumen(decimal consumo, int porcentaje, int personas)
    {
        decimal propina = Propina(consumo, porcentaje);
        decimal total = consumo + propina;
        return (propina, total, Dividir(total, personas)[0]);
    }

    public static Dictionary<string, decimal> PorConsumo(Dictionary<string, decimal> consumos, int porcentaje)
    {
        var paga = consumos.ToDictionary(c => c.Key, c => c.Value + Propina(c.Value, porcentaje));
        decimal suma = consumos.Values.Sum();
        decimal diferencia = suma + Propina(suma, porcentaje) - paga.Values.Sum();
        if (diferencia != 0) paga[consumos.MaxBy(c => c.Value).Key] += diferencia;
        return paga;
    }
}
