Operacion op = Sumar;
Console.WriteLine(op(6, 3));

op = Multiplicar;
Console.WriteLine(op(6, 3));

Console.WriteLine(Aplicar(Restar, 10, 4));

int Sumar(int a, int b) => a + b;
int Restar(int a, int b) => a - b;
int Multiplicar(int a, int b) => a * b;

int Aplicar(Operacion f, int x, int y) => f(x, y);

delegate int Operacion(int a, int b);
