int edad = 36;                 // número entero
double altura = 1.75;          // número con decimales
string nombre = "Grace";       // texto
char inicial = 'G';            // un solo carácter
bool programa = true;          // verdadero o falso

Console.WriteLine($"{nombre} ({inicial}), {edad} años, {altura} m. ¿Programa? {programa}");
Console.WriteLine(edad.GetType());
Console.WriteLine(altura.GetType());
Console.WriteLine(programa.GetType());
