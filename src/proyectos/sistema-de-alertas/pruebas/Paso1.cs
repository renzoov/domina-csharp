static class Paso1
{
    [Prueba("Medir avisa a un suscriptor")]
    static void Avisa()
    {
        var s = new Sensor("cocina");
        Lectura? recibida = null;
        s.Midio += l => recibida = l;
        s.Medir(21.5);
        Afirmar.Igual(new Lectura("cocina", 21.5), recibida, "lo que recibió el suscriptor");
    }

    [Prueba("Avisa a todos los suscritos")]
    static void Todos()
    {
        var s = new Sensor("patio");
        int avisos = 0;
        s.Midio += _ => avisos++;
        s.Midio += _ => avisos++;
        s.Medir(10);
        Afirmar.Igual(2, avisos, "avisos con dos suscriptores");
    }

    [Prueba("Sin suscriptores, Medir no lanza")]
    static void Nadie() => new Sensor("sótano").Medir(5);
}
