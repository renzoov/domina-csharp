string csv = "12,7,30,5,18,22,9";

// Suma los números SIN Split ni Substring: recorre el texto como ReadOnlySpan<char>
// buscando las comas con IndexOf, y usa int.Parse sobre cada pedazo.
int suma = 0;
ReadOnlySpan<char> resto = csv;
while (!resto.IsEmpty)
{
    int coma = resto.IndexOf(',');
    ReadOnlySpan<char> pedazo = coma < 0 ? resto : resto[..coma];
    suma += int.Parse(pedazo);
    resto = coma < 0 ? [] : resto[(coma + 1)..];
}

Console.WriteLine(suma);
