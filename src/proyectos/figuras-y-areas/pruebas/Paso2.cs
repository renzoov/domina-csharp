static class Paso2
{
    [Prueba("El área de un círculo de radio 1 es π")]
    static void AreaUno() => Afirmar.Cerca(Math.PI, new Circulo(1).Area(), 1e-9, "new Circulo(1).Area()");

    [Prueba("El área crece con el cuadrado del radio")]
    static void AreaCinco() => Afirmar.Cerca(78.5398, new Circulo(5).Area(), 1e-3, "new Circulo(5).Area()");

    [Prueba("El perímetro es 2·π·r")]
    static void Perimetro() => Afirmar.Cerca(31.4159, new Circulo(5).Perimetro(), 1e-3, "new Circulo(5).Perimetro()");

    [Prueba("Se describe con lo que heredó")]
    static void Describe() => Afirmar.Igual("Círculo: área 78.54, perímetro 31.42", new Circulo(5).Describir());

    [Prueba("Un radio de 0 lanza ArgumentOutOfRangeException")]
    static void RadioCero() => Afirmar.Lanza<ArgumentOutOfRangeException>(() => new Circulo(0), "new Circulo(0)");
}
