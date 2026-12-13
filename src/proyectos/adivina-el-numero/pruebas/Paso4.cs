static class Paso4
{
    static Task<Salida> Jugar(int secreto, params string[] lineas)
    {
        NumeroSecreto.Fijos.Clear();
        NumeroSecreto.Fijos.Enqueue(secreto);
        return Programa.Correr(lineas);
    }

    [Prueba("Si escribes texto, avisa y vuelve a preguntar")]
    static async Task Texto()
    {
        var s = await Jugar(42, "hola", "42");
        Afirmar.Contiene("Escribe un número del 1 al 100.", s.Texto, "con la entrada «hola»");
        Afirmar.Contiene("¡Correcto!", s.Texto, "después de «hola», el «42» tenía que ser un acierto");
    }

    [Prueba("Un número fuera del 1 al 100 tampoco vale")]
    static async Task FueraDeRango()
    {
        var s = await Jugar(42, "0", "101", "42");
        Afirmar.Igual(2, s.Cuantas("Escribe un número del 1 al 100."), "avisos con 0 y 101");
    }

    [Prueba("Una entrada inválida no gasta un intento")]
    static async Task NoGasta() => Afirmar.Contiene("¡Correcto! Intentos: 1", (await Jugar(42, "hola", "500", "42")).Texto, "con «hola», «500» y «42»");
}
