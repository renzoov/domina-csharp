public class ProlijoTests
{
    [Fact(DisplayName = "Agrega using System.Threading.Tasks si falta")]
    public async Task AgregaUsing()
    {
        var arreglado = Prueba.Lf(await Prueba.Arreglar("""
            class C { async void Guardar() { await System.Threading.Tasks.Task.Delay(1); } }
            """));
        Assert.StartsWith("using System.Threading.Tasks;", arreglado);
        Assert.Contains("async Task Guardar()", arreglado);
        Assert.Single(System.Text.RegularExpressions.Regex.Matches(arreglado, "using System.Threading.Tasks;"));
    }

    [Fact(DisplayName = "No repite el using si ya está")]
    public async Task NoRepite()
    {
        var arreglado = await Prueba.Arreglar("""
            using System;
            using System.Threading.Tasks;
            class C { async void Guardar() { await Task.Delay(1); } }
            """);
        Assert.Single(System.Text.RegularExpressions.Regex.Matches(arreglado, "using System.Threading.Tasks;"));
    }

    [Fact(DisplayName = "Conserva los comentarios y los espacios")]
    public async Task Comentarios()
    {
        var arreglado = Prueba.Lf(await Prueba.Arreglar("""
            using System.Threading.Tasks;
            class C
            {
                // Guarda todo
                public   async void /* ojo */ Guardar() { await Task.Delay(1); }
            }
            """));
        Assert.Contains("    // Guarda todo\n    public   async Task /* ojo */ Guardar()", arreglado);
    }

    [Fact(DisplayName = "No ofrece arreglo para las lambdas")]
    public async Task SinLambdas()
    {
        var (_, acciones) = await Prueba.Arreglos("""
            using System;
            using System.Threading.Tasks;
            class C { void Hacer() { Action a = async () => await Task.Delay(1); a(); } }
            """);
        Assert.Empty(acciones);
    }
}
