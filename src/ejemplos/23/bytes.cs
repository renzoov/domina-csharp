int numero = 258;                       // 258 = 1 × 256 + 2
byte[] bytes = BitConverter.GetBytes(numero);

Console.WriteLine($"Un int ocupa {bytes.Length} bytes");
Console.WriteLine(string.Join(" ", bytes));
Console.WriteLine($"¿El byte menos significativo va primero? {BitConverter.IsLittleEndian}");
Console.WriteLine(Convert.ToString(numero, 2).PadLeft(32, '0'));
