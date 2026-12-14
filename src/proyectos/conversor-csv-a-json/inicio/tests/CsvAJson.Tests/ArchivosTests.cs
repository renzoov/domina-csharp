using System.Text.Json;
using CsvAJson;

public class ArchivosTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("csvajson-").FullName;
    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private string Csv(string texto) { var ruta = Path.Combine(_dir, "entrada.csv"); File.WriteAllText(ruta, texto); return ruta; }
    private const string Datos = "codigo,nombre,precio,stock,alta\nA,Uno,1.50,1,2026-01-01\nB,Dos,abc,1,2026-01-01\nC,Tres,3,0,2026-01-03\n";

    [Fact(DisplayName = "Escribe solo los productos válidos")]
    public void Escribe()
    {
        var json = Path.Combine(_dir, "salida.json");
        Conversor.Convertir(Csv(Datos), json);
        using var doc = JsonDocument.Parse(File.ReadAllText(json));
        Assert.Equal(["A", "C"], doc.RootElement.EnumerateArray().Select(p => p.GetProperty("codigo").GetString()));
    }

    [Fact(DisplayName = "El informe cuenta los convertidos y lista los errores")]
    public void Informe()
    {
        var informe = Conversor.Convertir(Csv(Datos), Path.Combine(_dir, "salida.json"));
        Assert.Equal(2, informe.Convertidos);
        Assert.Equal(["Línea 3: el precio «abc» no es un número"], informe.Errores);
    }

    [Fact(DisplayName = "Los dos archivos quedan cerrados")]
    public void Cerrados()
    {
        var csv = Csv(Datos);
        var json = Path.Combine(_dir, "salida.json");
        Conversor.Convertir(csv, json);
        // Si alguno quedó abierto, borrarlo lanza IOException (en Windows) o abrirlo en exclusiva falla.
        using (File.Open(csv, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { }
        using (File.Open(json, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { }
    }

    [Fact(DisplayName = "Si el CSV no existe, lanza FileNotFoundException")]
    public void NoExiste() => Assert.Throws<FileNotFoundException>(() => Conversor.Convertir(Path.Combine(_dir, "no.csv"), Path.Combine(_dir, "s.json")));
}
