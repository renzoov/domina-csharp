string s = "programar";
Console.WriteLine(s[^1]);
Console.WriteLine(s[2, 4]);          // indexador de extensión con dos parámetros

static class ExtensionesTexto
{
    extension(string texto)
    {
        public string this[int desde, int cantidad] => texto.Substring(desde, cantidad);
    }
}
