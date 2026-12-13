string[] nombres = ["Grace", "Ada", "Linus", "Bjarne", "Anders"];

Array.Sort(nombres, (a, b) => a.Length.CompareTo(b.Length));
Console.WriteLine(string.Join(" ", nombres));

var largos = Array.FindAll(nombres, n => n.Length > 4);
Console.WriteLine(string.Join(" ", largos));

Func<int, int> cuadrado = x => x * x;
Func<int, int, bool> divisible = (a, b) =>
{
    if (b == 0) return false;
    return a % b == 0;
};
Console.WriteLine($"{cuadrado(7)} {divisible(10, 5)} {divisible(10, 0)}");

Action<string> gritar = static s => Console.WriteLine(s.ToUpper() + "!");
gritar("lambda");
