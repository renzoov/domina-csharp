static class Paso2
{
    static Inventario Con(params Producto[] ps) { var inv = new Inventario(); foreach (var p in ps) inv.Registrar(p); return inv; }

    [Prueba("Rebajar 10 % a 12.50 lo deja en 11.25")]
    static void Rebaja()
    {
        var inv = Con(new Producto("CAF-01", "Café", 12.50m));
        inv.Rebajar("CAF-01", 10);
        Afirmar.Igual("Café · 11.25 · 0 en stock", Paso2Ayuda.Precio(inv, "CAF-01"));
    }

    [Prueba("Redondea a 2 decimales")]
    static void Redondeo()
    {
        var inv = Con(new Producto("TE-04", "Té verde", 9.99m));
        inv.Rebajar("TE-04", 15);
        Afirmar.Igual("Té verde · 8.49 · 0 en stock", Paso2Ayuda.Precio(inv, "TE-04"), "9.99 con 15 % menos (8.4915)");
    }

    [Prueba("El producto original no cambia")]
    static void Original()
    {
        var cafe = new Producto("CAF-01", "Café", 12.50m);
        var inv = Con(cafe);
        inv.Rebajar("CAF-01", 50);
        Afirmar.Igual(12.50m, cafe.Precio, "el precio del producto que se registró");
    }

    [Prueba("Un código que no existe lanza KeyNotFoundException")]
    static void NoExiste() => Afirmar.Lanza<KeyNotFoundException>(() => Con().Rebajar("PAN-09", 10), "Rebajar(\"PAN-09\", 10)");
}

// Lee el producto guardado sin depender de Buscar (que llega en el paso 4).
static class Paso2Ayuda
{
    public static string Precio(Inventario inv, string codigo)
    {
        var campo = typeof(Inventario).GetField("_productos", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var p = ((Dictionary<string, Producto>)campo!.GetValue(inv)!)[codigo];
        return $"{p.Nombre} · {p.Precio:0.00} · {inv.Cantidad(codigo)} en stock";
    }
}
