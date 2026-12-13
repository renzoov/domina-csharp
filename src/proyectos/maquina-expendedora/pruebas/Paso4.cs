static class Paso4
{
    [Prueba("Cancelar devuelve el saldo")]
    static void Devuelve()
    {
        var r = Maquina.Procesar(new ConSaldo(150), new Cancelar());
        Afirmar.Igual(new Esperando(), r.Estado, "el estado");
        Afirmar.Igual("Devolviendo 1.50", r.Mensaje, "el mensaje");
    }

    [Prueba("Cancelar sin saldo")]
    static void Nada()
    {
        var r = Maquina.Procesar(new Esperando(), new Cancelar());
        Afirmar.Igual(new Esperando(), r.Estado, "el estado");
        Afirmar.Igual("No hay nada que devolver", r.Mensaje, "el mensaje");
    }

    [Prueba("Elegir sin saldo")]
    static void SinSaldo()
    {
        var r = Maquina.Procesar(new Esperando(), new Elegir("A1"));
        Afirmar.Igual(new Esperando(), r.Estado, "el estado");
        Afirmar.Igual("Primero ingresa monedas", r.Mensaje, "el mensaje");
    }

    [Prueba("Una compra completa de principio a fin")]
    static void Completa()
    {
        Estado estado = new Esperando();
        List<string> pantalla = [];
        foreach (Accion a in new Accion[] { new Elegir("A2"), new Moneda(100), new Moneda(200), new Elegir("A2"), new Cancelar() })
        {
            var r = Maquina.Procesar(estado, a);
            estado = r.Estado;
            pantalla.Add(r.Mensaje);
        }
        Afirmar.SecuenciaIgual(["Primero ingresa monedas", "Saldo: 1.00", "Saldo: 3.00", "Entregando Galletas. Vuelto: 1.00", "No hay nada que devolver"], pantalla);
    }
}
