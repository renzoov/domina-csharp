static class Paso2
{
    [Prueba("Sin mayúsculas da el motivo")]
    static void SinMayus() => Afirmar.Igual("No tiene mayúsculas", Reglas.TieneMayuscula("abcdefgh"), "TieneMayuscula(\"abcdefgh\")");

    [Prueba("Una mayúscula en cualquier lugar alcanza")]
    static void ConMayus() => Afirmar.Nulo(Reglas.TieneMayuscula("abcdEfgh"), "TieneMayuscula(\"abcdEfgh\")");

    [Prueba("La Ñ también es mayúscula")]
    static void Enie() => Afirmar.Nulo(Reglas.TieneMayuscula("añoÑ2026"), "TieneMayuscula(\"añoÑ2026\")");

    [Prueba("Sin números da el motivo")]
    static void SinNumero() => Afirmar.Igual("No tiene números", Reglas.TieneNumero("Segura"), "TieneNumero(\"Segura\")");

    [Prueba("Con un número se cumple")]
    static void ConNumero() => Afirmar.Nulo(Reglas.TieneNumero("Segura7"), "TieneNumero(\"Segura7\")");
}
