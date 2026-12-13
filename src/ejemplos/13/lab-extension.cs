int[] temperaturas = [18, 22, 25, 19, 30];
Console.WriteLine(temperaturas.Rango);
Console.WriteLine(temperaturas.MayoresA(20));
Console.WriteLine("ojo".EsPalindromo());
Console.WriteLine("casa".EsPalindromo());

// Escribe un bloque extension con:
// - una propiedad Rango para int[] (máximo menos mínimo)
// - un método MayoresA(int) para int[] que cuente cuántos superan el valor
// - un método EsPalindromo() para string
static class Extensiones
{
    extension(int[] xs)
    {
        public int Rango => xs.Max() - xs.Min();
        public int MayoresA(int valor) => xs.Count(x => x > valor);
    }

    extension(string s)
    {
        public bool EsPalindromo() => s.SequenceEqual(s.Reverse());
    }
}
