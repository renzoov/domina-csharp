static class Paso2
{
    [Prueba("MayorQue recuerda su límite")]
    static void Mayor()
    {
        var mas30 = Condiciones.MayorQue(30);
        var mas10 = Condiciones.MayorQue(10);
        Afirmar.Verdadero(mas30(new("x", 31)), "MayorQue(30) con 31");
        Afirmar.Falso(mas30(new("x", 20)), "MayorQue(30) con 20");
        Afirmar.Verdadero(mas10(new("x", 20)), "MayorQue(10) con 20: cada lambda tiene su propio límite");
    }

    [Prueba("DelSensor mira el nombre")]
    static void Sensor()
    {
        var cocina = Condiciones.DelSensor("cocina");
        Afirmar.Verdadero(cocina(new("cocina", 0)), "DelSensor(\"cocina\") con una lectura de la cocina");
        Afirmar.Falso(cocina(new("patio", 0)), "DelSensor(\"cocina\") con una lectura del patio");
    }

    [Prueba("Y se cumple solo si se cumplen las dos")]
    static void Ambas()
    {
        var c = Condiciones.Y(Condiciones.DelSensor("cocina"), Condiciones.MayorQue(30));
        Afirmar.Verdadero(c(new("cocina", 35)), "cocina a 35");
        Afirmar.Falso(c(new("cocina", 25)), "cocina a 25");
        Afirmar.Falso(c(new("patio", 35)), "patio a 35");
    }
}
