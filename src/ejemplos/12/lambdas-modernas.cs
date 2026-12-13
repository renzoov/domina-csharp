var sumar = (int a, int b) => a + b;              // tipo natural: Func<int, int, int>
Console.WriteLine(sumar.GetType().Name);

var saludar = (string nombre = "mundo") => $"¡Hola, {nombre}!";   // parámetros por defecto
Console.WriteLine(saludar());
Console.WriteLine(saludar("Ada"));

var juntar = (params string[] partes) => string.Join("-", partes);
Console.WriteLine(juntar("a", "b", "c"));

var parsear = object (string s) => int.TryParse(s, out int n) ? n : s;   // tipo de retorno explícito
Console.WriteLine($"{parsear("12").GetType().Name} {parsear("x").GetType().Name}");

Func<int, int> doble = Doblar;                    // grupo de métodos con tipo natural
var otraVez = Doblar;
Console.WriteLine(otraVez(21));

static int Doblar(int x) => x * 2;
