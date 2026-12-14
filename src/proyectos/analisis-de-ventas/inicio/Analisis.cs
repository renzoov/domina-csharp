public static class Analisis
{
    // Paso 1: las unidades vendidas en ese mes.
    public static int Unidades(IEnumerable<Venta> ventas, int mes)
    {
        throw new NotImplementedException();
    }

    // Paso 2: cada venta unida con su producto.
    public static List<Linea> Lineas(IEnumerable<Venta> ventas, IEnumerable<Producto> productos)
    {
        throw new NotImplementedException();
    }

    // Paso 3: el total de cada mes con ventas, ordenado por mes.
    public static List<(int Mes, decimal Total)> PorMes(IEnumerable<Venta> ventas, IEnumerable<Producto> productos)
    {
        throw new NotImplementedException();
    }

    // Paso 4: los que más gastaron.
    public static List<(string Nombre, decimal Total)> MejoresClientes(
        IEnumerable<Venta> ventas, IEnumerable<Producto> productos, IEnumerable<Cliente> clientes, int cuantos)
    {
        throw new NotImplementedException();
    }

    // Paso 5: los productos que nadie compró, en orden alfabético.
    public static List<string> SinVentas(IEnumerable<Venta> ventas, IEnumerable<Producto> productos)
    {
        throw new NotImplementedException();
    }
}
