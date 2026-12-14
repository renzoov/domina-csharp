namespace LectorDeLogs;

// La versión de siempre: correcta, fácil de leer… y crea siete strings y un arreglo por línea.
// No la cambies: las pruebas y los benchmarks comparan tu versión con esta.
public static class Ingenuo
{
    public static (int Lineas, int Errores, Dictionary<string, Ruta> PorRuta) Analizar(TextReader lector)
    {
        int lineas = 0, errores = 0;
        var porRuta = new Dictionary<string, Ruta>();
        while (lector.ReadLine() is { } linea)
        {
            if (linea.Length == 0) continue;
            var campos = linea.Split(' ');
            lineas++;
            if (campos[1] == "ERROR") errores++;
            int ms = int.Parse(campos[5].Replace("ms", ""));
            porRuta.TryGetValue(campos[3], out var r);
            porRuta[campos[3]] = new Ruta(r.Pedidos + 1, r.TotalMs + ms);
        }
        return (lineas, errores, porRuta);
    }
}
