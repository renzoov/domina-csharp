#define PRUEBA

#if PRUEBA
Console.WriteLine("Modo de prueba: datos de ejemplo");
#else
Console.WriteLine("Modo normal");
#endif

#region Cálculo
int total = 2 + 2;
Console.WriteLine(total);
#endregion

#pragma warning disable CS0219
int sinUsar = 1;
#pragma warning restore CS0219
