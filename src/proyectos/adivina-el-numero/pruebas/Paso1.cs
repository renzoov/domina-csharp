static class Paso1
{
    static Task<Salida> Jugar(int secreto, params string[] lineas)
    {
        NumeroSecreto.Fijos.Clear();
        NumeroSecreto.Fijos.Enqueue(secreto);
        return Programa.Correr(lineas);
    }

    [Prueba("Si te pasas, dice «Más bajo»")]
    static async Task Bajo() => Afirmar.Contiene("Más bajo", (await Jugar(42, "50")).Texto, "con el secreto 42 y el intento 50");

    [Prueba("Si te quedas corto, dice «Más alto»")]
    static async Task Alto() => Afirmar.Contiene("Más alto", (await Jugar(42, "10")).Texto, "con el secreto 42 y el intento 10");

    [Prueba("Si aciertas, dice «¡Correcto! Intentos: 1»")]
    static async Task Acierto() => Afirmar.Contiene("¡Correcto! Intentos: 1", (await Jugar(42, "42")).Texto, "con el secreto 42 y el intento 42");
}
