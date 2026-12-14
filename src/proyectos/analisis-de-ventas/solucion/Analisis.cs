public static class Analisis
{
    public static int Unidades(IEnumerable<Venta> ventas, int mes) =>
        ventas.Where(v => v.Fecha.Month == mes).Sum(v => v.Cantidad);

    public static List<Linea> Lineas(IEnumerable<Venta> ventas, IEnumerable<Producto> productos) =>
        (from v in ventas
         join p in productos on v.ProductoId equals p.Id
         select new Linea(v.Fecha, p.Nombre, v.Cantidad * p.Precio)).ToList();

    public static List<(int Mes, decimal Total)> PorMes(IEnumerable<Venta> ventas, IEnumerable<Producto> productos) =>
        Lineas(ventas, productos)
            .GroupBy(l => l.Fecha.Month)
            .Select(g => (Mes: g.Key, Total: g.Sum(l => l.Importe)))
            .OrderBy(x => x.Mes)
            .ToList();

    public static List<(string Nombre, decimal Total)> MejoresClientes(
        IEnumerable<Venta> ventas, IEnumerable<Producto> productos, IEnumerable<Cliente> clientes, int cuantos) =>
        ventas.Join(productos, v => v.ProductoId, p => p.Id, (v, p) => (v.ClienteId, Importe: v.Cantidad * p.Precio))
            .GroupBy(x => x.ClienteId, (id, xs) => (Id: id, Total: xs.Sum(x => x.Importe)))
            .Join(clientes, t => t.Id, c => c.Id, (t, c) => (Nombre: c.Nombre, t.Total))
            .OrderByDescending(x => x.Total).ThenBy(x => x.Nombre)
            .Take(cuantos)
            .ToList();

    public static List<string> SinVentas(IEnumerable<Venta> ventas, IEnumerable<Producto> productos)
    {
        var vendidos = ventas.Select(v => v.ProductoId).ToHashSet();
        return productos.Where(p => !vendidos.Contains(p.Id)).Select(p => p.Nombre).Order().ToList();
    }
}
