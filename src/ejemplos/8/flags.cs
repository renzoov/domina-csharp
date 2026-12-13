Permiso p = Permiso.Leer | Permiso.Escribir;
Console.WriteLine(p);
Console.WriteLine(p.HasFlag(Permiso.Escribir));
Console.WriteLine(p.HasFlag(Permiso.Borrar));

p |= Permiso.Borrar;     // agregar
p &= ~Permiso.Leer;      // quitar
Console.WriteLine(p);
Console.WriteLine((int)p);

[Flags]
enum Permiso
{
    Ninguno = 0,
    Leer = 1,
    Escribir = 2,
    Borrar = 4,
    Todo = Leer | Escribir | Borrar,
}
