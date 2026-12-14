using Fuga;

public class EtiquetasTests
{
    [Fact(DisplayName = "Guarda y lee la etiqueta de un objeto")]
    public void Guarda()
    {
        var a = new object();
        var b = new object();
        Etiquetas.Poner(a, "uno");
        Etiquetas.Poner(b, "dos");
        Etiquetas.Poner(a, "otra vez");
        Assert.Equal("otra vez", Etiquetas.Leer(a));
        Assert.Equal("dos", Etiquetas.Leer(b));
        Assert.Null(Etiquetas.Leer(new object()));
    }

    [Fact(DisplayName = "Distingue objetos iguales pero distintos")]
    public void PorReferencia()
    {
        var a = new Pedido(1, "/");
        var b = new Pedido(1, "/");
        Etiquetas.Poner(a, "a");
        Etiquetas.Poner(b, "b");
        Assert.Equal("a", Etiquetas.Leer(a));
    }

    [Fact(DisplayName = "Etiquetar un objeto no impide que se libere")]
    public void SeLibera()
    {
        var pedido = Recolector.Crear(() => { var p = new Pedido(7, "/x"); Etiquetas.Poner(p, "siete"); return p; });
        Assert.False(Recolector.SigueVivo(pedido), "el pedido sigue vivo: las etiquetas lo apuntan");
    }
}
