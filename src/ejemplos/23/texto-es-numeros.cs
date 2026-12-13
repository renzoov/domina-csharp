string palabra = "C#";
foreach (char c in palabra)
    Console.WriteLine($"'{c}' = {(int)c} = {Convert.ToString(c, 2).PadLeft(8, '0')}");
