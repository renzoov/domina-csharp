public static class Maquina
{
    public static bool EsMonedaValida(int centimos) => centimos is 10 or 20 or 50 or 100 or 200;

    public static Respuesta Procesar(Estado estado, Accion accion) => (estado, accion) switch
    {
        (_, Moneda m) when !EsMonedaValida(m.Centimos) => new(estado, $"Moneda rechazada: {Dinero.Texto(m.Centimos)}"),
        (Esperando, Moneda m) => new(new ConSaldo(m.Centimos), $"Saldo: {Dinero.Texto(m.Centimos)}"),
        (ConSaldo s, Moneda m) => new(new ConSaldo(s.Saldo + m.Centimos), $"Saldo: {Dinero.Texto(s.Saldo + m.Centimos)}"),

        (ConSaldo, Elegir { Codigo: var codigo }) when !Catalogo.Productos.ContainsKey(codigo) => new(estado, $"No existe el código {codigo}"),
        (ConSaldo { Saldo: var saldo }, Elegir { Codigo: var codigo }) when saldo < Catalogo.Productos[codigo].Precio =>
            new(estado, $"Faltan {Dinero.Texto(Catalogo.Productos[codigo].Precio - saldo)} para {Catalogo.Productos[codigo].Nombre}"),
        (ConSaldo { Saldo: var saldo }, Elegir { Codigo: var codigo }) =>
            new(new Esperando(), $"Entregando {Catalogo.Productos[codigo].Nombre}. Vuelto: {Dinero.Texto(saldo - Catalogo.Productos[codigo].Precio)}"),

        (ConSaldo s, Cancelar) => new(new Esperando(), $"Devolviendo {Dinero.Texto(s.Saldo)}"),
        (Esperando, Cancelar) => new(estado, "No hay nada que devolver"),
        (Esperando, Elegir) => new(estado, "Primero ingresa monedas"),
        _ => new(estado, "No entiendo esa acción"),
    };

    public static int[] Vuelto(int centimos)
    {
        List<int> monedas = [];
        foreach (var m in new[] { 200, 100, 50, 20, 10 })
            while (centimos >= m) { monedas.Add(m); centimos -= m; }
        return [.. monedas];
    }

    public static string DescribirVuelto(int[] monedas) => monedas switch
    {
        [] => "Sin vuelto",
        [var una] => $"Una moneda de {Dinero.Texto(una)}",
        [var mayor, .., var menor] => $"{monedas.Length} monedas, de {Dinero.Texto(mayor)} a {Dinero.Texto(menor)}",
    };
}
