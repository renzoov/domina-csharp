string texto = "el gato y el perro y el loro";
var cuenta = new Dictionary<string, int>();

foreach (string palabra in texto.Split(' '))
{
    cuenta.TryGetValue(palabra, out int actual);
    cuenta[palabra] = actual + 1;
}

foreach (var (palabra, veces) in cuenta)
    Console.WriteLine($"{palabra}: {veces}");
