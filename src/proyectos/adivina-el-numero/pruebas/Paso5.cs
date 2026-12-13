static class Paso5
{
    static Task<Salida> Jugar(int[] secretos, params string[] lineas)
    {
        NumeroSecreto.Fijos.Clear();
        foreach (var s in secretos) NumeroSecreto.Fijos.Enqueue(s);
        return Programa.Correr(lineas);
    }

    [Prueba("Al terminar pregunta «¿Otra partida? (s/n)»")]
    static async Task Pregunta() => Afirmar.Contiene("¿Otra partida? (s/n)", (await Jugar([42], "42", "n")).Texto);

    [Prueba("Con «n» se despide")]
    static async Task Despide() => Afirmar.Contiene("¡Gracias por jugar!", (await Jugar([42], "42", "n")).Texto);

    [Prueba("Con «s» juega otra partida con un número nuevo")]
    static async Task OtraPartida()
    {
        var s = await Jugar([42, 7], "42", "s", "7", "n");
        Afirmar.Igual(2, s.Cuantas("¡Correcto! Intentos: 1"), "aciertos con 42 en la primera partida y 7 en la segunda");
        Afirmar.Contiene("¡Gracias por jugar!", s.Ultima, "la última línea");
    }

    [Prueba("También pregunta después de perder")]
    static async Task TrasPerder()
    {
        var s = await Jugar([42], "1", "2", "3", "4", "5", "6", "7", "n");
        Afirmar.Contiene("¿Otra partida? (s/n)", s.Texto);
        Afirmar.Contiene("¡Gracias por jugar!", s.Texto);
    }
}
