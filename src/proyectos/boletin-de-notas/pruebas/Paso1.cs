static class Paso1
{
    [Prueba("El promedio de 14, 16 y 18 es 16")]
    static void Simple() => Afirmar.Igual(16.0, Boletin.Promedio([14, 16, 18]), "Promedio([14, 16, 18])");

    [Prueba("No pierde los decimales")]
    static void Decimales() => Afirmar.Igual(11.5, Boletin.Promedio([11, 12]), "Promedio([11, 12])");

    [Prueba("Una lista vacía tiene promedio 0")]
    static void Vacia() => Afirmar.Igual(0.0, Boletin.Promedio([]), "Promedio([])");
}
