// Cuenta cuántas vocales (a, e, i, o, u, con o sin tilde, mayúsculas o minúsculas)
// tiene la frase, y cuántos espacios.
string frase = "Árbol de Sintaxis Abstracta e IL";
int vocales = 0, espacios = 0;
foreach (char c in frase.ToLower())
{
    switch (c)
    {
        case 'a' or 'e' or 'i' or 'o' or 'u' or 'á' or 'é' or 'í' or 'ó' or 'ú':
            vocales++;
            break;
        case ' ':
            espacios++;
            break;
    }
}
Console.WriteLine($"Vocales: {vocales}");
Console.WriteLine($"Espacios: {espacios}");
