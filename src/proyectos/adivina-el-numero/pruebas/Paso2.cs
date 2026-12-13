static class Paso2
{
    static Task<Salida> Jugar(int secreto, params string[] lineas)
    {
        NumeroSecreto.Fijos.Clear();
        NumeroSecreto.Fijos.Enqueue(secreto);
        return Programa.Correr(lineas);
    }

    [Prueba("Sigue preguntando hasta que aciertes")]
    static async Task Repite()
    {
        var s = await Jugar(37, "50", "25", "37");
        Afirmar.Igual(3, s.Cuantas("Adivina"), "veces que preguntó con 50, 25 y 37 (el secreto era 37)");
    }

    [Prueba("Da una pista en cada intento")]
    static async Task Pistas()
    {
        var s = await Jugar(37, "50", "25", "37");
        Afirmar.Contiene("Más bajo", s.Texto);
        Afirmar.Contiene("Más alto", s.Texto);
    }

    [Prueba("Cuenta bien los intentos")]
    static async Task Cuenta() => Afirmar.Contiene("¡Correcto! Intentos: 3", (await Jugar(37, "50", "25", "37")).Texto);
}
