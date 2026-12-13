int[] notas = [20, 15, 11, 7, -1, 21];
foreach (int n in notas)
    Console.WriteLine($"{n,3}: {Calificar(n)}");

char[] letras = ['a', 'Z', '5', '#'];
foreach (char c in letras)
    Console.WriteLine($"'{c}': {TipoCaracter(c)}");

string Calificar(int nota) => nota switch
{
    < 0 or > 20 => "nota inválida",
    >= 18 => "excelente",
    >= 14 => "bien",
    >= 11 => "aprobado",
    _ => "desaprobado",
};

string TipoCaracter(char c) => c switch
{
    >= 'a' and <= 'z' or >= 'A' and <= 'Z' => "letra",
    >= '0' and <= '9' => "dígito",
    _ => "símbolo",
};
