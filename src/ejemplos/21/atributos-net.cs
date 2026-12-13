using System.Diagnostics;
using System.Runtime.CompilerServices;

Antiguo();
Registrar("arrancó");
Depurar("esto solo se ve en Debug");

[Obsolete("Usa Nuevo() en su lugar")]
static void Antiguo() => Console.WriteLine("método antiguo");

static void Registrar(string mensaje,
    [CallerMemberName] string metodo = "",
    [CallerLineNumber] int linea = 0) =>
    Console.WriteLine($"[{metodo}:{linea}] {mensaje}");

[Conditional("DEBUG")]
static void Depurar(string m) => Console.WriteLine(m);
