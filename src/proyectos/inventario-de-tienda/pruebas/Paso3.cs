static class Paso3
{
    static Inventario Nuevo() { var inv = new Inventario(); inv.Registrar(new("CAF-01", "Café", 12.50m)); return inv; }

    [Prueba("Entrada suma a la cantidad")]
    static void Entrada()
    {
        var inv = Nuevo();
        inv.Entrada("CAF-01", 10);
        Afirmar.Igual(10, inv.Cantidad("CAF-01"), "cantidad después de Entrada(\"CAF-01\", 10)");
    }

    [Prueba("Salida resta")]
    static void Salida()
    {
        var inv = Nuevo();
        inv.Entrada("CAF-01", 10);
        inv.Salida("CAF-01", 3);
        Afirmar.Igual(7, inv.Cantidad("CAF-01"), "cantidad después de entrar 10 y salir 3");
    }

    [Prueba("No se puede sacar más de lo que hay")]
    static void SinStock()
    {
        var inv = Nuevo();
        inv.Entrada("CAF-01", 2);
        Afirmar.Lanza<InvalidOperationException>(() => inv.Salida("CAF-01", 5), "Salida de 5 con 2 en stock");
        Afirmar.Igual(2, inv.Cantidad("CAF-01"), "la cantidad después de la salida fallida");
    }

    [Prueba("Una cantidad de 0 o negativa lanza ArgumentOutOfRangeException")]
    static void CantidadMala()
    {
        Afirmar.Lanza<ArgumentOutOfRangeException>(() => Nuevo().Entrada("CAF-01", 0), "Entrada(\"CAF-01\", 0)");
        Afirmar.Lanza<ArgumentOutOfRangeException>(() => Nuevo().Salida("CAF-01", -1), "Salida(\"CAF-01\", -1)");
    }
}
