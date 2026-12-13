static class Paso1
{
    [Prueba("Una contraseña corta da el motivo")]
    static void Corta() => Afirmar.Igual("Tiene menos de 8 caracteres", Reglas.LargoMinimo("Ab1"), "LargoMinimo(\"Ab1\")");

    [Prueba("Con 8 caracteres justos, se cumple")]
    static void Justa() => Afirmar.Nulo(Reglas.LargoMinimo("abcdefgh"), "LargoMinimo(\"abcdefgh\")");

    [Prueba("Una larga también se cumple")]
    static void Larga() => Afirmar.Nulo(Reglas.LargoMinimo("una contraseña bastante larga"));
}
