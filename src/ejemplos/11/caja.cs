var cajaTexto = new Caja<string>("hola");
var cajaNumero = new Caja<int>(42);
Console.WriteLine($"{cajaTexto.Contenido.ToUpper()} {cajaNumero.Contenido + 1}");

var par = new Par<string, int>("edad", 36);
Console.WriteLine(par);

class Caja<T>(T contenido)
{
    public T Contenido { get; } = contenido;
}

record Par<TClave, TValor>(TClave Clave, TValor Valor);
