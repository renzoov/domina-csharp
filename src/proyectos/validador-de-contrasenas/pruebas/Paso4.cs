static class Paso4
{
    [Prueba("Una buena dice «Contraseña válida.»")]
    static void Valida() => Afirmar.Igual("Contraseña válida.", Validador.Explicar("Segura2026"));

    [Prueba("Una mala explica todos los motivos")]
    static void Mala() => Afirmar.Igual("No sirve: tiene menos de 8 caracteres, no tiene mayúsculas.", Validador.Explicar("hola123"), "Explicar(\"hola123\")");

    [Prueba("Con un solo motivo no hay coma")]
    static void Uno() => Afirmar.Igual("No sirve: no tiene números.", Validador.Explicar("SinNumeros"), "Explicar(\"SinNumeros\")");
}
