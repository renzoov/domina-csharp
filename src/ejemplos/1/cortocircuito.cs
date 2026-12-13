string? texto = null;

// && no evalúa la derecha si la izquierda ya es false: no hay error
bool largo = texto != null && texto.Length > 3;
Console.WriteLine(largo);

int llamadas = 0;
bool Revisar() { llamadas++; return true; }

bool r1 = true || Revisar();
bool r2 = false || Revisar();
Console.WriteLine($"Revisar se llamó {llamadas} vez.");
