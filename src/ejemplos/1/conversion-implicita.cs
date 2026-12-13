int entero = 42;
long largo = entero;        // implícita: un long puede guardar cualquier int
double real = entero;       // implícita
Console.WriteLine($"{largo} {real}");

double precio = 9.99;
int truncado = (int)precio; // explícita: se pierden los decimales
Console.WriteLine(truncado);
Console.WriteLine((int)-9.99);
Console.WriteLine((int)Math.Round(precio));
