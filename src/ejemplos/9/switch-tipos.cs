object[] valores = [7, -3, 0, "", "C#", 2.5, true];
foreach (var v in valores)
    Console.WriteLine($"{v,-5} → {Clasificar(v)}");

string Clasificar(object v) => v switch
{
    int n when n > 0 => "entero positivo",
    int n when n < 0 => "entero negativo",
    int => "cero",
    string { Length: 0 } => "texto vacío",
    string s => $"texto «{s}»",
    double d => $"decimal {d}",
    _ => "otra cosa",
};
