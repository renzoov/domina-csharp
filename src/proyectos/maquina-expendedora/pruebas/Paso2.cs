static class Paso2
{
    [Prueba("Una moneda en Esperando pasa a ConSaldo")]
    static void Primera()
    {
        var r = Maquina.Procesar(new Esperando(), new Moneda(100));
        Afirmar.Igual(new ConSaldo(100), r.Estado, "el estado");
        Afirmar.Igual("Saldo: 1.00", r.Mensaje, "el mensaje");
    }

    [Prueba("Otra moneda suma al saldo")]
    static void Suma()
    {
        var r = Maquina.Procesar(new ConSaldo(100), new Moneda(50));
        Afirmar.Igual(new ConSaldo(150), r.Estado, "el estado");
        Afirmar.Igual("Saldo: 1.50", r.Mensaje, "el mensaje");
    }

    [Prueba("Una moneda inválida se rechaza")]
    static void Rechazada()
    {
        var r = Maquina.Procesar(new Esperando(), new Moneda(5));
        Afirmar.Igual(new Esperando(), r.Estado, "el estado");
        Afirmar.Igual("Moneda rechazada: 0.05", r.Mensaje, "el mensaje");
    }

    [Prueba("Rechazar no toca el saldo")]
    static void RechazoConSaldo() => Afirmar.Igual(new ConSaldo(70), Maquina.Procesar(new ConSaldo(70), new Moneda(500)).Estado, "estado después de una moneda de 500 con 0.70");
}
