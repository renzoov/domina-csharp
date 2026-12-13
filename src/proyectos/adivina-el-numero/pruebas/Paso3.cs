static class Paso3
{
    static readonly string[] SieteFallos = ["50", "25", "60", "70", "80", "90", "99"];

    static Task<Salida> Jugar(int secreto, params string[] lineas)
    {
        NumeroSecreto.Fijos.Clear();
        NumeroSecreto.Fijos.Enqueue(secreto);
        return Programa.Correr(lineas);
    }

    [Prueba("Con 7 fallos se acaba la partida")]
    static async Task SeAcaba() => Afirmar.Contiene("Te quedaste sin intentos", (await Jugar(42, SieteFallos)).Texto, "después de 7 intentos fallidos");

    [Prueba("Dice cuál era el número")]
    static async Task DiceElNumero() => Afirmar.Contiene("Te quedaste sin intentos. El número era 42.", (await Jugar(42, SieteFallos)).Texto);

    [Prueba("No pide un octavo intento")]
    static async Task NoHayOctavo()
    {
        var s = await Jugar(42, [.. SieteFallos, "42"]);
        Afirmar.Igual(7, s.Cuantas("Adivina"), "veces que preguntó");
        Afirmar.Falso(s.Texto.Contains("¡Correcto!"), "con 7 intentos gastados, un octavo «42» no debería contar como acierto");
    }

    [Prueba("Si aciertas antes, no dice que te quedaste sin intentos")]
    static async Task GanaAntes() => Afirmar.Falso((await Jugar(42, "50", "42")).Texto.Contains("Te quedaste sin intentos"), "acertó en el segundo intento y aun así dijo «Te quedaste sin intentos»");
}
