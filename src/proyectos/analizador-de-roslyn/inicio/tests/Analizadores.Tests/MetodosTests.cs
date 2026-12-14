using Analizadores;

public class MetodosTests
{
    [Fact(DisplayName = "Avisa en un método async void")]
    public async Task Avisa()
    {
        var avisos = await Prueba.Avisos("""
            using System.Threading.Tasks;
            class C { public async void Guardar() { await Task.Delay(1); } }
            """);
        var aviso = Assert.Single(avisos);
        Assert.Equal("DCS001", aviso.Id);
    }

    [Fact(DisplayName = "Subraya el «void» y nombra al método")]
    public async Task Subraya()
    {
        var aviso = Assert.Single(await Prueba.Avisos("""
            using System.Threading.Tasks;
            class C { async void Cargar() { await Task.Delay(1); } }
            """));
        Assert.Equal("void", Prueba.Subrayado(aviso));
        Assert.Contains("'Cargar'", aviso.GetMessage());
    }

    [Fact(DisplayName = "No avisa si es async Task o si no es async")]
    public async Task NoAvisa()
    {
        Assert.Empty(await Prueba.Avisos("""
            using System.Threading.Tasks;
            class C
            {
                public async Task Guardar() { await Task.Delay(1); }
                public void Limpiar() { }
                public async Task<int> Contar() { await Task.Delay(1); return 1; }
            }
            """));
    }
}
