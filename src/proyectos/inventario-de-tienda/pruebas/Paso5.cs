static class Paso5
{
    static Inventario Movido()
    {
        var inv = new Inventario();
        inv.Registrar(new("CAF-01", "Café", 12.50m));
        inv.Registrar(new("TE-04", "Té verde", 8m));
        inv.Entrada("CAF-01", 10);
        inv.Salida("CAF-01", 3);
        inv.Entrada("TE-04", 2);
        return inv;
    }

    [Prueba("Guarda cada movimiento en orden")]
    static void Historial() => Afirmar.SecuenciaIgual(
        [new Movimiento("CAF-01", TipoMovimiento.Entrada, 10), new Movimiento("CAF-01", TipoMovimiento.Salida, 3), new Movimiento("TE-04", TipoMovimiento.Entrada, 2)],
        Movido().Historial);

    [Prueba("Una salida fallida no queda en el historial")]
    static void Fallida()
    {
        var inv = Movido();
        try { inv.Salida("TE-04", 99); } catch (InvalidOperationException) { }
        Afirmar.Igual(3, inv.Historial.Count, "movimientos después de una salida que no se pudo hacer");
    }

    [Prueba("Desde afuera no se puede cambiar el historial")]
    static void SoloLectura()
    {
        var inv = Movido();
        if (inv.Historial is List<Movimiento> lista) lista.Add(new Movimiento("X", TipoMovimiento.Entrada, 1));
        Afirmar.Igual(3, inv.Historial.Count, "Historial devuelve tu propia List: desde afuera se le agregó un movimiento");
    }

    [Prueba("El valor total suma cantidad × precio")]
    static void Valor() => Afirmar.Igual(103.50m, Movido().ValorTotal(), "7 × 12.50 + 2 × 8");
}
