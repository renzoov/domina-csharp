for (int i = 1; i <= 4; i++)
{
    string tipo = i switch
    {
        1 => "uno",
        2 or 3 => "medio",
        _ => "fin",
    };
    if (tipo == "medio") continue;
    Console.WriteLine($"{i}: {tipo}");
}
int k = 10;
do { k -= 4; } while (k > 0);
Console.WriteLine(k);
