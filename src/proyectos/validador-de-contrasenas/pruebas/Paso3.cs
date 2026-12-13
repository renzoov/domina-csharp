static class Paso3
{
    [Prueba("Una contraseña buena no tiene motivos")]
    static void Buena() => Afirmar.Igual(0, Validador.Validar("Segura2026").Count, "motivos de \"Segura2026\"");

    [Prueba("«abcdefgh» da dos motivos")]
    static void Dos() => Afirmar.SecuenciaIgual(["No tiene mayúsculas", "No tiene números"], Validador.Validar("abcdefgh"));

    [Prueba("Los motivos van en el orden de las reglas")]
    static void Orden() => Afirmar.SecuenciaIgual(["Tiene menos de 8 caracteres", "No tiene mayúsculas", "No tiene números"], Validador.Validar("abc"));
}
