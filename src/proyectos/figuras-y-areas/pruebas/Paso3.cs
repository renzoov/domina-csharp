static class Paso3
{
    [Prueba("Un rectángulo de 4 por 3 tiene área 12 y perímetro 14")]
    static void Rectangulo()
    {
        var r = new Rectangulo(4, 3);
        Afirmar.Cerca(12, r.Area(), 1e-9, "new Rectangulo(4, 3).Area()");
        Afirmar.Cerca(14, r.Perimetro(), 1e-9, "new Rectangulo(4, 3).Perimetro()");
    }

    [Prueba("El triángulo 3, 4, 5 tiene área 6 (Herón)")]
    static void Triangulo() => Afirmar.Cerca(6, new Triangulo(3, 4, 5).Area(), 1e-9, "new Triangulo(3, 4, 5).Area()");

    [Prueba("El perímetro del triángulo suma los tres lados")]
    static void PerimetroTriangulo() => Afirmar.Cerca(12, new Triangulo(3, 4, 5).Perimetro(), 1e-9);

    [Prueba("Un lado de 0 lanza ArgumentException")]
    static void LadoCero()
    {
        Afirmar.Lanza<ArgumentException>(() => new Rectangulo(0, 3), "new Rectangulo(0, 3)");
        Afirmar.Lanza<ArgumentException>(() => new Triangulo(3, 0, 5), "new Triangulo(3, 0, 5)");
    }

    [Prueba("1, 2 y 10 no forman un triángulo")]
    static void Imposible() => Afirmar.Lanza<ArgumentException>(() => new Triangulo(1, 2, 10), "new Triangulo(1, 2, 10)");
}
