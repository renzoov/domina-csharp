// Un analizador léxico mínimo, para ver qué hace la primera fase del compilador
string codigo = "int total = precio * 2; // doble";

foreach (var (tipo, texto) in Lexico(codigo))
    Console.WriteLine($"{tipo,-14} «{texto}»");

static IEnumerable<(string Tipo, string Texto)> Lexico(string s)
{
    string[] palabrasClave = ["int", "string", "var", "if", "return"];
    int i = 0;
    while (i < s.Length)
    {
        char c = s[i];
        if (char.IsWhiteSpace(c)) { i++; continue; }
        if (c == '/' && i + 1 < s.Length && s[i + 1] == '/')
        {
            yield return ("Comentario", s[i..]);       // en Roslyn: trivia, no un token
            yield break;
        }
        int inicio = i;
        if (char.IsLetter(c) || c == '_')
        {
            while (i < s.Length && (char.IsLetterOrDigit(s[i]) || s[i] == '_')) i++;
            string palabra = s[inicio..i];
            yield return (palabrasClave.Contains(palabra) ? "PalabraClave" : "Identificador", palabra);
        }
        else if (char.IsDigit(c))
        {
            while (i < s.Length && char.IsDigit(s[i])) i++;
            yield return ("Número", s[inicio..i]);
        }
        else
        {
            i++;
            yield return ("Símbolo", c.ToString());
        }
    }
}
