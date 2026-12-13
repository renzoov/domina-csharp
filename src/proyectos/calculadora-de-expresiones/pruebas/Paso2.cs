static class Paso2
{
    [Prueba("Muestra cada caso de la unión")]
    static void Cada()
    {
        Afirmar.Igual("3.5", Lexico.Mostrar(new Numero(3.5)), "un Numero(3.5)");
        Afirmar.Igual("*", Lexico.Mostrar(new Operador('*')), "un Operador('*')");
        Afirmar.Igual("(", Lexico.Mostrar(new Parentesis(true)), "un paréntesis que abre");
        Afirmar.Igual(")", Lexico.Mostrar(new Parentesis(false)), "un paréntesis que cierra");
    }

    [Prueba("Un número entero se muestra sin decimales")]
    static void Entero() => Afirmar.Igual("2", Lexico.Mostrar(new Numero(2)));

    [Prueba("Junta los tokens con un espacio")]
    static void Junta() => Afirmar.Igual("2 + 3 * ( 4 - 1 )", Lexico.Mostrar(Lexico.Partir("2+3*(4-1)")));
}
