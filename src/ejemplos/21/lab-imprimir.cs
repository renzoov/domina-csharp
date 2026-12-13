using System.Reflection;

Console.WriteLine(Describir(new Libro("Rayuela", "Cortázar", 1963)));
Console.WriteLine(Describir(new Punto(3, 4)));

// Con reflexión, devuelve «Tipo { Prop1 = valor1, Prop2 = valor2 }» para cualquier objeto
static string Describir(object obj)
{
    var t = obj.GetType();
    var props = t.GetProperties().Select(p => $"{p.Name} = {p.GetValue(obj)}");
    return $"{t.Name} {{ {string.Join(", ", props)} }}";
}

class Libro(string titulo, string autor, int anio)
{
    public string Titulo => titulo;
    public string Autor => autor;
    public int Anio => anio;
}

class Punto(int x, int y)
{
    public int X => x;
    public int Y => y;
}
