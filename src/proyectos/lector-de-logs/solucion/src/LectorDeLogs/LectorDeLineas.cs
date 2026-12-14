using System.Buffers;

namespace LectorDeLogs;

public static class LectorDeLineas
{
    public static void Leer(TextReader lector, Action<ReadOnlySpan<char>> porLinea, int tamanoInicial = 4096, ArrayPool<char>? pool = null)
    {
        pool ??= ArrayPool<char>.Shared;
        char[] arreglo = pool.Rent(tamanoInicial);
        int usados = 0;
        try
        {
            while (true)
            {
                // Lleno y sin ningún \n: la línea es más larga que el arreglo. Uno del doble.
                if (usados == arreglo.Length)
                {
                    char[] mayor = pool.Rent(arreglo.Length * 2);
                    arreglo.AsSpan(0, usados).CopyTo(mayor);
                    pool.Return(arreglo);
                    arreglo = mayor;
                }

                int leidos = lector.Read(arreglo.AsSpan(usados));
                if (leidos == 0) break;
                usados += leidos;

                var pendiente = arreglo.AsSpan(0, usados);
                int salto;
                while ((salto = pendiente.IndexOf('\n')) >= 0)
                {
                    Entregar(pendiente[..salto], porLinea);
                    pendiente = pendiente[(salto + 1)..];
                }
                // Lo que quedó es el comienzo de una línea: al principio del arreglo, a esperar el resto.
                pendiente.CopyTo(arreglo);
                usados = pendiente.Length;
            }
            Entregar(arreglo.AsSpan(0, usados), porLinea);
        }
        finally
        {
            pool.Return(arreglo);
        }
    }

    private static void Entregar(ReadOnlySpan<char> linea, Action<ReadOnlySpan<char>> porLinea)
    {
        if (linea.EndsWith('\r')) linea = linea[..^1];
        if (!linea.IsEmpty) porLinea(linea);
    }

    public static Estadisticas Analizar(TextReader lector)
    {
        var e = new Estadisticas();
        Leer(lector, e.Agregar);
        return e;
    }
}
