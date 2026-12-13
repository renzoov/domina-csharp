int saldo = 100;
int mes = 0;

while (saldo > 0)
{
    mes++;
    saldo -= 30;
    Console.WriteLine($"Mes {mes}: quedan {saldo}");
}
Console.WriteLine($"Se acabó en {mes} meses.");
