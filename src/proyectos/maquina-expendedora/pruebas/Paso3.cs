static class Paso3
{
    [Prueba("Con saldo suficiente entrega y da el vuelto")]
    static void Entrega()
    {
        var r = Maquina.Procesar(new ConSaldo(250), new Elegir("A2"));
        Afirmar.Igual(new Esperando(), r.Estado, "el estado");
        Afirmar.Igual("Entregando Galletas. Vuelto: 0.50", r.Mensaje, "el mensaje");
    }

    [Prueba("Con el monto justo, vuelto 0.00")]
    static void Justo() => Afirmar.Igual("Entregando Agua. Vuelto: 0.00", Maquina.Procesar(new ConSaldo(150), new Elegir("A1")).Mensaje);

    [Prueba("Si no alcanza, dice cuánto falta y guarda el saldo")]
    static void Falta()
    {
        var r = Maquina.Procesar(new ConSaldo(100), new Elegir("B1"));
        Afirmar.Igual(new ConSaldo(100), r.Estado, "el estado");
        Afirmar.Igual("Faltan 1.50 para Chocolate", r.Mensaje, "el mensaje");
    }

    [Prueba("Un código que no existe")]
    static void NoExiste()
    {
        var r = Maquina.Procesar(new ConSaldo(100), new Elegir("C9"));
        Afirmar.Igual(new ConSaldo(100), r.Estado, "el estado");
        Afirmar.Igual("No existe el código C9", r.Mensaje, "el mensaje");
    }
}
