static class Paso4
{
    static Inventario Nuevo() { var inv = new Inventario(); inv.Registrar(new("CAF-01", "Café", 12.50m)); return inv; }

    [Prueba("Buscar devuelve el producto")]
    static void Encuentra() => Afirmar.Igual(new Producto("CAF-01", "Café", 12.50m), Nuevo().Buscar("CAF-01"));

    [Prueba("Si no existe, Buscar devuelve null")]
    static void NoEncuentra() => Afirmar.Nulo(Nuevo().Buscar("PAN-09"), "Buscar(\"PAN-09\")");

    [Prueba("Describir muestra nombre, precio y stock")]
    static void Describe()
    {
        var inv = Nuevo();
        inv.Entrada("CAF-01", 7);
        Afirmar.Igual("Café · 12.50 · 7 en stock", inv.Describir("CAF-01"));
    }

    [Prueba("Describir un código que no existe no lanza")]
    static void DescribeNada() => Afirmar.Igual("No existe el producto PAN-09", Nuevo().Describir("PAN-09"));
}
