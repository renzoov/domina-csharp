public static class Validador
{
    // Paso 3: los motivos de todas las reglas que no se cumplen, en orden.
    public static List<string> Validar(string clave)
    {
        throw new NotImplementedException();
    }

    // Paso 4: «Contraseña válida.» o «No sirve: motivo, motivo.»
    public static string Explicar(string clave)
    {
        throw new NotImplementedException();
    }

    // Paso 5: lanza ArgumentNullException o ClaveInvalidaException.
    public static void Exigir(string? clave)
    {
        throw new NotImplementedException();
    }
}

// Paso 5: la excepción que lanza Exigir. Le falta la propiedad Motivos y un constructor.
public class ClaveInvalidaException : Exception
{
}
