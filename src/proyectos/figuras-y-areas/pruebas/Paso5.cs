static class Paso5
{
    [Prueba("Figura implementa IComparable<Figura>")]
    static void Interfaz() => Afirmar.Verdadero(new Circulo(1) is IComparable<Figura>, "Figura todavía no implementa IComparable<Figura>");

    [Prueba("Compara por área")]
    static void Compara()
    {
        var chica = new Triangulo(3, 4, 5);
        var grande = new Rectangulo(4, 3);
        Afirmar.Verdadero(((IComparable<Figura>)grande).CompareTo(chica) > 0, "un rectángulo de área 12 debería ir después de un triángulo de área 6");
        Afirmar.Verdadero(((IComparable<Figura>)chica).CompareTo(grande) < 0, "un triángulo de área 6 debería ir antes que un rectángulo de área 12");
    }

    [Prueba("Sort() las ordena de la más chica a la más grande")]
    static void Ordena()
    {
        List<Figura> figuras = [new Circulo(5), new Rectangulo(4, 3), new Triangulo(3, 4, 5)];
        figuras.Sort();
        Afirmar.SecuenciaIgual(["Triángulo", "Rectángulo", "Círculo"], figuras.Select(f => f.Nombre));
    }
}
