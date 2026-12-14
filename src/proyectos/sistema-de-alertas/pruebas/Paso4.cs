static class Paso4
{
    [Prueba("Solo avisa cuando se cumple la condición")]
    static void Filtra()
    {
        var s = new Sensor("cocina");
        List<double> alertas = [];
        Central.Suscribir(s, Condiciones.MayorQue(30), l => alertas.Add(l.Valor));
        foreach (var v in new[] { 24.0, 31.5, 29.0, 40.0 }) s.Medir(v);
        Afirmar.SecuenciaIgual([31.5, 40.0], alertas);
    }

    [Prueba("Dispose() da de baja")]
    static void Baja()
    {
        var s = new Sensor("cocina");
        int avisos = 0;
        var suscripcion = Central.Suscribir(s, _ => true, _ => avisos++);
        s.Medir(1);
        suscripcion.Dispose();
        s.Medir(2);
        Afirmar.Igual(1, avisos, "avisos: uno antes de la baja y ninguno después");
    }

    [Prueba("Dar de baja a uno no afecta a los otros")]
    static void Otros()
    {
        var s = new Sensor("cocina");
        int a = 0, b = 0;
        var primera = Central.Suscribir(s, _ => true, _ => a++);
        Central.Suscribir(s, _ => true, _ => b++);
        primera.Dispose();
        s.Medir(1);
        Afirmar.Igual(0, a, "avisos al que se dio de baja");
        Afirmar.Igual(1, b, "avisos al que sigue suscrito");
    }
}
