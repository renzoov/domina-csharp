int numero = 1234;
int digitos = 0;

do
{
    numero /= 10;
    digitos++;
} while (numero != 0);

Console.WriteLine($"Tiene {digitos} dígitos");

int cero = 0, cuenta = 0;
do { cero /= 10; cuenta++; } while (cero != 0);
Console.WriteLine($"El 0 tiene {cuenta} dígito");
