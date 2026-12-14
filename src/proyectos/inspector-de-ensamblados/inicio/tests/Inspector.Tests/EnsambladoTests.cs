public class EnsambladoTests
{
    [Fact(DisplayName = "Lee el nombre y la versión")]
    public void NombreYVersion()
    {
        using var i = Muestras.Abrir();
        Assert.Equal("Muestra", i.Nombre);
        Assert.Equal(new Version(1, 2, 3, 0), i.Version);
    }

    [Fact(DisplayName = "Lista los ensamblados que usa, ordenados")]
    public void Referencias()
    {
        using var i = Muestras.Abrir();
        Assert.Contains("System.Runtime", i.Referencias);
        Assert.Equal(i.Referencias.Order(StringComparer.Ordinal), i.Referencias);
    }

    [Fact(DisplayName = "Un archivo que no es .NET lanza BadImageFormatException")]
    public void NoEsNet()
    {
        var ruta = Path.GetTempFileName();
        try
        {
            File.WriteAllBytes(ruta, new byte[512]);
            Assert.Throws<BadImageFormatException>(() => { using var i = new Inspeccion.Inspector(ruta); _ = i.Nombre; });
        }
        finally { File.Delete(ruta); }
    }
}
