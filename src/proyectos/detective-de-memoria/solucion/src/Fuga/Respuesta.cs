using System.Buffers;
using System.Text;

namespace Fuga;

public static class Respuesta
{
    public static void Escribir(Stream salida, int tamano, string html)
    {
        // Un arreglo prestado: el pool puede dar uno más grande, así que se usa solo «tamano».
        var arreglo = ArrayPool<byte>.Shared.Rent(tamano);
        try
        {
            var datos = arreglo.AsSpan(0, tamano);
            int escritos = Encoding.UTF8.GetBytes(html, datos);
            datos[escritos..].Fill((byte)' ');
            salida.Write(datos);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(arreglo);
        }
    }
}
