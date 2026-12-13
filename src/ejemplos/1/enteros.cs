Console.WriteLine($"int:  {int.MinValue} a {int.MaxValue}");
Console.WriteLine($"long: {long.MinValue} a {long.MaxValue}");
Console.WriteLine($"byte: {byte.MinValue} a {byte.MaxValue}");
Console.WriteLine($"Un int ocupa {sizeof(int)} bytes; un long, {sizeof(long)}.");

int millon = 1_000_000;       // los guiones bajos solo ayudan a leer
int hex = 0xFF;               // hexadecimal
int bin = 0b1010;             // binario
Console.WriteLine($"{millon} {hex} {bin}");
