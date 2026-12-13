static class Paso4
{
    static List<Figura> Mezcla() => [new Rectangulo(4, 3), new Circulo(5), new Triangulo(3, 4, 5)];

    [Prueba("Suma las áreas de figuras de distintos tipos")]
    static void Total() => Afirmar.Cerca(96.5398, Figuras.AreaTotal(Mezcla()), 1e-3, "círculo de radio 5 + rectángulo 4×3 + triángulo 3, 4, 5");

    [Prueba("Sin figuras, el área total es 0")]
    static void Vacia() => Afirmar.Igual(0.0, Figuras.AreaTotal([]));

    [Prueba("Encuentra la de mayor área")]
    static void Mayor() => Afirmar.Igual("Círculo", Figuras.LaMasGrande(Mezcla())?.Nombre);

    [Prueba("Sin figuras, LaMasGrande devuelve null")]
    static void Ninguna() => Afirmar.Nulo(Figuras.LaMasGrande([]));
}
