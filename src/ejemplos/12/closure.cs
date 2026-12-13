var contador = CrearContador();
Console.WriteLine(contador());
Console.WriteLine(contador());
Console.WriteLine(contador());

var otro = CrearContador();
Console.WriteLine(otro());

Func<int> CrearContador()
{
    int cuenta = 0;          // vive mientras viva la lambda que la captura
    return () => ++cuenta;
}
