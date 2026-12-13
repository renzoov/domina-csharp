static class Paso5
{
    [Prueba("Cada uno paga lo suyo más su propina")]
    static void LoSuyo()
    {
        var paga = Cuenta.PorConsumo(new() { ["Ana"] = 40m, ["Beto"] = 60m }, 10);
        Afirmar.Igual(44m, paga["Ana"], "lo que paga Ana (consumió 40, 10 %)");
        Afirmar.Igual(66m, paga["Beto"], "lo que paga Beto (consumió 60, 10 %)");
    }

    [Prueba("La suma da el total con propina, al centavo")]
    static void SumaExacta()
    {
        var paga = Cuenta.PorConsumo(new() { ["Ana"] = 10.05m, ["Beto"] = 10.05m, ["Caro"] = 10.05m }, 15);
        Afirmar.Igual(34.67m, paga.Values.Sum(), "la suma con tres consumos de 10.05 y 15 %");
    }

    [Prueba("La diferencia la paga el que más consumió")]
    static void ElQueMas()
    {
        var paga = Cuenta.PorConsumo(new() { ["Ana"] = 10.05m, ["Beto"] = 20.10m, ["Caro"] = 10.05m }, 15);
        Afirmar.Igual(11.56m, paga["Ana"], "lo que paga Ana");
        Afirmar.Igual(23.11m, paga["Beto"], "lo que paga Beto, que consumió más");
    }

    [Prueba("Están todos los que consumieron")]
    static void Todos() => Afirmar.Igual(3, Cuenta.PorConsumo(new() { ["Ana"] = 1m, ["Beto"] = 2m, ["Caro"] = 3m }, 10).Count, "personas en el resultado");
}
