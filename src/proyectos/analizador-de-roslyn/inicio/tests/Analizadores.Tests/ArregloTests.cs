using Analizadores;

public class ArregloTests
{
    [Fact(DisplayName = "Ofrece «Cambiar a async Task»")]
    public async Task Ofrece()
    {
        var (_, acciones) = await Prueba.Arreglos("""
            using System.Threading.Tasks;
            class C { async void Guardar() { await Task.Delay(1); } }
            """);
        Assert.Equal(AsyncVoidArreglo.Titulo, Assert.Single(acciones).Title);
    }

    [Fact(DisplayName = "Cambia void por Task en un método")]
    public async Task Metodo()
    {
        Assert.Equal(Prueba.Lf("""
            using System.Threading.Tasks;
            class C { async Task Guardar() { await Task.Delay(1); } }
            """), Prueba.Lf(await Prueba.Arreglar("""
            using System.Threading.Tasks;
            class C { async void Guardar() { await Task.Delay(1); } }
            """)));
    }

    [Fact(DisplayName = "Y en una función local")]
    public async Task Local()
    {
        var arreglado = await Prueba.Arreglar("""
            using System.Threading.Tasks;
            class C { void Hacer() { Guardar(); async void Guardar() { await Task.Delay(1); } } }
            """);
        Assert.Contains("async Task Guardar()", arreglado);
    }
}
