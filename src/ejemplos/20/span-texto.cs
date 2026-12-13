string linea = "2026-11-10;Lima;1234.50";

long antes = GC.GetAllocatedBytesForCurrentThread();
string[] partes = linea.Split(';');                    // crea un arreglo y 3 strings
int anioSplit = int.Parse(partes[0][..4]);
long conSplit = GC.GetAllocatedBytesForCurrentThread() - antes;

antes = GC.GetAllocatedBytesForCurrentThread();
ReadOnlySpan<char> s = linea;
int primerPuntoYComa = s.IndexOf(';');
int anioSpan = int.Parse(s[..4]);                       // sin crear strings
ReadOnlySpan<char> ciudad = s[(primerPuntoYComa + 1)..s.LastIndexOf(';')];
long conSpan = GC.GetAllocatedBytesForCurrentThread() - antes;

Console.WriteLine($"{anioSplit} {anioSpan} {ciudad}");
Console.WriteLine($"Con Split: {conSplit} bytes asignados");
Console.WriteLine($"Con Span: {conSpan} bytes asignados");
