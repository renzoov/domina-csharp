using System.Globalization;

public static class Lexico
{
    public static List<Token> Partir(string texto)
    {
        List<Token> tokens = [];
        int i = 0;
        while (i < texto.Length)
        {
            char c = texto[i];
            if (char.IsWhiteSpace(c)) { i++; continue; }
            if (char.IsDigit(c))
            {
                int j = i;
                while (j < texto.Length && (char.IsDigit(texto[j]) || texto[j] == '.')) j++;
                tokens.Add(new Numero(double.Parse(texto[i..j], CultureInfo.InvariantCulture)));
                i = j;
                continue;
            }
            tokens.Add(c switch
            {
                '+' or '-' or '*' or '/' => new Operador(c),
                '(' or ')' => new Parentesis(Abre: c == '('),
                _ => throw new FormatException($"Carácter inesperado: {c}"),
            });
            i++;
        }
        return tokens;
    }

    public static string Mostrar(Token token) => token switch
    {
        Numero n => n.Valor.ToString(CultureInfo.InvariantCulture),
        Operador o => o.Simbolo.ToString(),
        Parentesis p => p.Abre ? "(" : ")",
        null => "",
    };

    public static string Mostrar(List<Token> tokens) => string.Join(" ", tokens.Select(Mostrar));
}
