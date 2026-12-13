string frase = "hola mundo desde C#";
Console.WriteLine(frase.Palabras);              // propiedad de extensión
Console.WriteLine(frase.EsCorta);
Console.WriteLine(frase.Titulo());
Console.WriteLine(string.Repetir("ab", 3));     // miembro estático de extensión

int[] xs = [3, 1, 2];
Console.WriteLine(xs.EstaVacio);

static class ExtensionesTexto
{
    extension(string s)
    {
        public int Palabras => s.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        public bool EsCorta => s.Length < 10;

        public string Titulo() =>
            string.Join(' ', s.Split(' ').Select(p => char.ToUpper(p[0]) + p[1..]));
    }

    extension(string)
    {
        public static string Repetir(string t, int veces) => string.Concat(Enumerable.Repeat(t, veces));
    }

    extension<T>(IEnumerable<T> fuente)
    {
        public bool EstaVacio => !fuente.Any();
    }
}
