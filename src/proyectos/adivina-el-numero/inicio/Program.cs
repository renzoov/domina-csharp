// Adivina el número: el programa piensa un número del 1 al 100 y tú lo adivinas con pistas.
// NumeroSecreto.Elegir() te da el número secreto (las pruebas lo fijan para saber cuál sale).

int secreto = NumeroSecreto.Elegir();

Console.Write("Adivina (1 a 100): ");
int intento = int.Parse(Console.ReadLine()!);

// Paso 1: escribe «Más alto», «Más bajo» o «¡Correcto! Intentos: 1»
