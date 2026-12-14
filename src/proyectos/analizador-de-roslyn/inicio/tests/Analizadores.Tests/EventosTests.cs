public class EventosTests
{
    [Fact(DisplayName = "No avisa en un manejador de eventos (object, EventArgs)")]
    public async Task Manejador()
    {
        Assert.Empty(await Prueba.Avisos("""
            using System;
            using System.Threading.Tasks;
            class C { async void AlHacerClic(object? sender, EventArgs e) { await Task.Delay(1); } }
            """));
    }

    [Fact(DisplayName = "Tampoco con una clase que hereda de EventArgs")]
    public async Task Derivada()
    {
        Assert.Empty(await Prueba.Avisos("""
            using System;
            using System.Threading.Tasks;
            class CambioEventArgs : EventArgs { }
            class C { async void AlCambiar(object sender, CambioEventArgs e) { await Task.Delay(1); } }
            """));
    }

    [Fact(DisplayName = "Pero sí si los parámetros no son de un evento")]
    public async Task NoEsEvento()
    {
        Assert.Single(await Prueba.Avisos("""
            using System.Threading.Tasks;
            class C { async void Procesar(object dato, string nombre) { await Task.Delay(1); } }
            """));
    }
}
