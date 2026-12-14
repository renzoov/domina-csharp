public class LocalesTests
{
    [Fact(DisplayName = "Avisa en una función local async void")]
    public async Task Local()
    {
        var aviso = Assert.Single(await Prueba.Avisos("""
            using System.Threading.Tasks;
            class C
            {
                void Hacer()
                {
                    Guardar();
                    async void Guardar() { await Task.Delay(1); }
                }
            }
            """));
        Assert.Equal("void", Prueba.Subrayado(aviso));
        Assert.Contains("'Guardar'", aviso.GetMessage());
    }

    [Fact(DisplayName = "Avisa en una lambda async que termina en un Action")]
    public async Task Lambda()
    {
        var aviso = Assert.Single(await Prueba.Avisos("""
            using System;
            using System.Threading.Tasks;
            class C { void Hacer() { Action a = async () => await Task.Delay(1); a(); } }
            """));
        Assert.StartsWith("async () =>", Prueba.Subrayado(aviso));
    }

    [Fact(DisplayName = "No avisa en una lambda async que termina en un Func<Task>")]
    public async Task LambdaBien()
    {
        Assert.Empty(await Prueba.Avisos("""
            using System;
            using System.Threading.Tasks;
            class C { void Hacer() { Func<Task> a = async () => await Task.Delay(1); Task.Run(async () => await Task.Delay(1)); } }
            """));
    }
}
