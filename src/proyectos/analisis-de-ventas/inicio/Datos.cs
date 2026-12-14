public record Cliente(int Id, string Nombre);
public record Producto(int Id, string Nombre, decimal Precio);
public record Venta(DateOnly Fecha, int ClienteId, int ProductoId, int Cantidad);

// Una venta con el nombre del producto y lo que costó.
public record Linea(DateOnly Fecha, string Producto, decimal Importe);

// Los datos de la tienda, para probar a mano en Program.cs.
public static class Datos
{
    public static readonly List<Cliente> Clientes = [new(1, "Ana"), new(2, "Beto"), new(3, "Lucía")];

    public static readonly List<Producto> Productos =
    [
        new(1, "Café", 25.50m), new(2, "Taza", 18m), new(3, "Termo", 60m), new(4, "Molinillo", 120m), new(5, "Linterna", 35m),
    ];

    public static readonly List<Venta> Ventas =
    [
        new(new(2026, 1, 8), 1, 1, 2), new(new(2026, 1, 20), 2, 2, 3), new(new(2026, 1, 25), 2, 1, 2),
        new(new(2026, 3, 2), 3, 4, 2), new(new(2026, 3, 14), 1, 1, 3), new(new(2026, 3, 30), 2, 2, 4),
        new(new(2026, 6, 11), 1, 2, 2), new(new(2026, 6, 18), 3, 2, 7),
    ];
}
