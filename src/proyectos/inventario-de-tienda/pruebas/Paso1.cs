static class Paso1
{
    static Producto Cafe() => new("CAF-01", "Café", 12.50m);

    [Prueba("Con los mismos datos, Equals da true")]
    static void Iguales() => Afirmar.Verdadero(Cafe().Equals(Cafe()), "dos productos CAF-01 / Café / 12.50 no son iguales");

    [Prueba("== también compara los datos")]
    static void IgualIgual() => Afirmar.Verdadero(Cafe() == Cafe(), "cafe1 == cafe2 dio false: compara si son el mismo objeto");

    [Prueba("Otro precio, otro producto")]
    static void Distintos() => Afirmar.Falso(Cafe() == new Producto("CAF-01", "Café", 13m), "un café a 12.50 y otro a 13 salen iguales");

    [Prueba("Un HashSet no guarda dos iguales")]
    static void Conjunto() => Afirmar.Igual(1, new HashSet<Producto> { Cafe(), Cafe() }.Count, "productos en el HashSet");

    [Prueba("ToString() muestra los datos")]
    static void Texto() => Afirmar.Igual("Producto { Codigo = CAF-01, Nombre = Café, Precio = 12.50 }", Cafe().ToString());
}
