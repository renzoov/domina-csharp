namespace LectorDeLogs;

// Escribe un log de prueba, siempre el mismo para la misma cantidad de líneas.
public static class Generador
{
    private static readonly string[] Rutas = ["/productos", "/carrito", "/pagar", "/buscar", "/usuarios/yo", "/"];
    private static readonly string[] Metodos = ["GET", "GET", "GET", "POST"];

    public static IEnumerable<string> Lineas(int cantidad, int semilla = 7)
    {
        var azar = new Random(semilla);
        var hora = new DateTime(2026, 3, 14, 10, 0, 0, DateTimeKind.Utc);
        for (int i = 0; i < cantidad; i++)
        {
            hora = hora.AddMilliseconds(azar.Next(1, 400));
            int r = azar.Next(100);
            var (nivel, estado) = r < 2 ? ("ERROR", 500) : r < 8 ? ("WARN", 404) : ("INFO", 200);
            yield return $"{hora:yyyy-MM-ddTHH:mm:ssZ} {nivel} {Metodos[azar.Next(Metodos.Length)]} {Rutas[azar.Next(Rutas.Length)]} {estado} {azar.Next(1, 120)}ms";
        }
    }

    public static void Escribir(string archivo, int cantidad) => File.WriteAllLines(archivo, Lineas(cantidad));
}
