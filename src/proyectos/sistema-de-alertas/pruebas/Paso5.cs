static class Paso5
{
    [Prueba("Si uno falla, los demás igual se enteran")]
    static void Siguen()
    {
        var s = new Sensor("cocina");
        int avisos = 0;
        s.Midio += _ => avisos++;
        s.Midio += _ => throw new InvalidOperationException("sin papel");
        s.Midio += _ => avisos++;
        s.Medir(30);
        Afirmar.Igual(2, avisos, "avisos a los dos que no fallan");
    }

    [Prueba("Guarda el error")]
    static void Guarda()
    {
        var s = new Sensor("cocina");
        s.Midio += _ => throw new InvalidOperationException("sin papel");
        s.Medir(30);
        Afirmar.SecuenciaIgual(["Falló un suscriptor: sin papel"], s.Errores);
    }

    [Prueba("Sin fallas, no hay errores")]
    static void Limpio()
    {
        var s = new Sensor("cocina");
        s.Midio += _ => { };
        s.Medir(30);
        Afirmar.Igual(0, s.Errores.Count, "errores");
    }
}
