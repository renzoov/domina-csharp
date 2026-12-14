using System.Text;

namespace Fuga;

// Tarea 5: escribe la respuesta: el html y, hasta completar «tamano» bytes, espacios.
public static class Respuesta
{
    public static void Escribir(Stream salida, int tamano, string html)
    {
        // TODO: 120 000 bytes nuevos por pedido van al Large Object Heap.
        var datos = new byte[tamano];
        int escritos = Encoding.UTF8.GetBytes(html, datos);
        datos.AsSpan(escritos).Fill((byte)' ');
        salida.Write(datos);
    }
}
