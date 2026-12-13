Console.WriteLine(Factorial(5));
Console.WriteLine(Factorial(20));

for (int i = 0; i <= 10; i++)
    Console.Write($"{Fibonacci(i)} ");
Console.WriteLine();

long Factorial(int n)
{
    if (n <= 1) return 1;          // caso base: aquí se detiene
    return n * Factorial(n - 1);   // caso recursivo: un problema más chico
}

int Fibonacci(int n) => n < 2 ? n : Fibonacci(n - 1) + Fibonacci(n - 2);
