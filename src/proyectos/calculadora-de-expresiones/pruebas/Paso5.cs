static class Paso5
{
    [Prueba("Una cuenta bien escrita da Ok")]
    static void Bien() => Afirmar.Igual(new Ok(11), Calculadora.Calcular("2 + 3 * (4 - 1)").Value);

    [Prueba("Un error de escritura da Error, sin lanzar")]
    static void Escritura()
    {
        Afirmar.Igual(new Error("Falta un número"), Calculadora.Calcular("2 + * 3").Value, "Calcular(\"2 + * 3\")");
        Afirmar.Igual(new Error("Carácter inesperado: x"), Calculadora.Calcular("2 x 3").Value, "Calcular(\"2 x 3\")");
    }

    [Prueba("Dividir por cero da Error")]
    static void Cero() => Afirmar.Igual(new Error("No se puede dividir por cero"), Calculadora.Calcular("1 / (2 - 2)").Value);

    [Prueba("Una expresión vacía da Error")]
    static void Vacia() => Afirmar.Igual(new Error("La expresión está vacía"), Calculadora.Calcular("   ").Value);

    [Prueba("Mostrar el resultado")]
    static void Muestra()
    {
        Afirmar.Igual("= 11", Calculadora.Mostrar(Calculadora.Calcular("2 + 3 * (4 - 1)")));
        Afirmar.Igual("= -1.5", Calculadora.Mostrar(Calculadora.Calcular("-(8 / 4) + 0.5")));
        Afirmar.Igual("Error: Falta cerrar un paréntesis", Calculadora.Mostrar(Calculadora.Calcular("3 * (2 + 1")));
    }
}
