Func<int, int, int> sumar = (a, b) => a + b;
Func<string> saludo = () => "hola";
Action<string> escribir = texto => Console.WriteLine(texto);
Predicate<int> esPar = n => n % 2 == 0;

escribir($"{sumar(2, 3)} {saludo()} {esPar(4)}");

List<int> numeros = [1, 2, 3, 4, 5, 6];
Console.WriteLine(string.Join(", ", numeros.FindAll(esPar)));

Console.WriteLine(Componer(x => x + 1, x => x * 10)(4));

Func<int, int> Componer(Func<int, int> f, Func<int, int> g) => x => g(f(x));
