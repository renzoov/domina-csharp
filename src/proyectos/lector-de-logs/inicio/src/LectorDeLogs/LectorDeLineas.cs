using System.Buffers;

namespace LectorDeLogs;

public static class LectorDeLineas
{
    // Tarea 4: lee el texto de a pedazos en un arreglo pedido a «pool» (ArrayPool<char>.Shared si es null)
    // y llama a porLinea con cada línea, sin el \n ni el \r del final. Las líneas vacías se saltan.
    // Una línea puede quedar cortada entre dos pedazos, y puede ser más larga que el arreglo.
    // Al terminar, todo lo pedido al pool se devuelve.
    public static void Leer(TextReader lector, Action<ReadOnlySpan<char>> porLinea, int tamanoInicial = 4096, ArrayPool<char>? pool = null)
    {
        // TODO
        throw new NotImplementedException();
    }

    // Tarea 5: todo junto.
    public static Estadisticas Analizar(TextReader lector)
    {
        // TODO
        throw new NotImplementedException();
    }
}
