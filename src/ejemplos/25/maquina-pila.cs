// Un intérprete de juguete para una máquina de pila, como la que describe el IL
(string Op, int Arg)[] programa =
[
    ("ldc", 3),      // apilar 3
    ("ldc", 4),      // apilar 4
    ("add", 0),      // sacar dos, apilar la suma
    ("ldc", 10),
    ("mul", 0),      // (3 + 4) * 10
    ("dup", 0),      // duplicar la cima
    ("ldc", 5),
    ("sub", 0),
    ("add", 0),      // 70 + (70 - 5)
    ("ret", 0),
];

var pila = new Stack<int>();
foreach (var (op, arg) in programa)
{
    switch (op)
    {
        case "ldc": pila.Push(arg); break;
        case "dup": pila.Push(pila.Peek()); break;
        case "add": { int b = pila.Pop(), a = pila.Pop(); pila.Push(a + b); break; }
        case "sub": { int b = pila.Pop(), a = pila.Pop(); pila.Push(a - b); break; }
        case "mul": { int b = pila.Pop(), a = pila.Pop(); pila.Push(a * b); break; }
        case "ret": Console.WriteLine($"ret → {pila.Pop()}"); continue;
    }
    Console.WriteLine($"{op,-4} {(op == "ldc" ? arg.ToString() : ""),-3} pila: [{string.Join(", ", pila.Reverse())}]");
}
