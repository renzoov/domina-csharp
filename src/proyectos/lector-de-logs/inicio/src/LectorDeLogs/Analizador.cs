namespace LectorDeLogs;

// Una línea: «2026-03-14T10:22:31Z INFO GET /productos 200 35ms»
// Campos:      0                    1    2   3          4   5
// Nada de Split, Substring, ToString ni string nuevos: solo cortes (Slice) de la misma línea.
public static class Analizador
{
    // Tarea 1: el campo número «indice» (separados por un espacio). Si no hay tantos, FormatException.
    public static ReadOnlySpan<char> Campo(ReadOnlySpan<char> linea, int indice)
    {
        // TODO
        throw new NotImplementedException();
    }

    // Tarea 1: INFO, WARN o ERROR. Cualquier otra cosa, FormatException.
    public static Nivel LeerNivel(ReadOnlySpan<char> linea)
    {
        // TODO
        throw new NotImplementedException();
    }

    // Tarea 2: el código de estado (campo 4) como número.
    public static int LeerEstado(ReadOnlySpan<char> linea)
    {
        // TODO
        throw new NotImplementedException();
    }

    // Tarea 2: la duración (campo 5, «35ms») en milisegundos.
    public static int LeerDuracion(ReadOnlySpan<char> linea)
    {
        // TODO
        throw new NotImplementedException();
    }
}
