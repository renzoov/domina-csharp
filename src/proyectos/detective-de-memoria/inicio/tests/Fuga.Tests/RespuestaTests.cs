using System.Text;
using Fuga;

// GC.GetTotalMemory mide todo el proceso: esta clase corre sola, sin otras pruebas en paralelo.
[CollectionDefinition("Sola", DisableParallelization = true)]
public class Sola { }

[Collection("Sola")]
public class RespuestaTests
{
    [Fact(DisplayName = "Escribe el html y completa con espacios")]
    public void Contenido()
    {
        var salida = new MemoryStream();
        Respuesta.Escribir(salida, 20, "<b>hola</b>");
        Assert.Equal("<b>hola</b>         ", Encoding.UTF8.GetString(salida.ToArray()));
    }

    [Fact(DisplayName = "Escribe exactamente «tamano» bytes")]
    public void Exacto()
    {
        var salida = new MemoryStream();
        for (int i = 0; i < 3; i++) Respuesta.Escribir(salida, 120_000, "<p>x</p>");
        Assert.Equal(360_000, salida.Length);
    }

    [Fact(DisplayName = "200 respuestas no piden 24 MB nuevos")]
    public void SinBasura()
    {
        Respuesta.Escribir(Stream.Null, 120_000, "<p>x</p>");
        long antes = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 200; i++) Respuesta.Escribir(Stream.Null, 120_000, "<p>x</p>");
        long bytes = GC.GetAllocatedBytesForCurrentThread() - antes;
        Assert.True(bytes < 100_000, $"pidieron {bytes / 1024} KB: cada arreglo de más de 85 000 bytes va al Large Object Heap");
    }

    [Fact(DisplayName = "Con todo arreglado, el servidor no retiene memoria")]
    public void Servidor()
    {
        // Primero 20 000 pedidos para que todo llegue a su tamaño (la caché se llena, las tablas crecen);
        // después, 20 000 más no deberían dejar nada.
        var s = new Servidor();
        for (int i = 0; i < 20_000; i++) s.Atender(Stream.Null);
        long antes = GC.GetTotalMemory(forceFullCollection: true);
        for (int i = 0; i < 20_000; i++) s.Atender(Stream.Null);
        long despues = GC.GetTotalMemory(forceFullCollection: true);
        Assert.Equal(0, s.Suscriptos);
        Assert.True(s.EnCache <= 100, $"la caché tiene {s.EnCache} páginas");
        Assert.True(despues - antes < 500_000, $"después de 20 000 pedidos quedaron retenidos {(despues - antes) / 1024} KB más");
    }
}
