int total = 0;

for (int i = 1; i <= 3; i++)
{
    int doble = i * 2;       // existe solo dentro de esta vuelta del bloque
    total += doble;
}
Console.WriteLine(total);

{
    string mensaje = "Un bloque suelto también crea un ámbito";
    Console.WriteLine(mensaje);
}
{
    string mensaje = "Otro mensaje, en otro bloque";
    Console.WriteLine(mensaje);
}
