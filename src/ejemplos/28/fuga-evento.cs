var reloj = new Reloj();
for (int i = 0; i < 3; i++)
{
    var pantalla = new Pantalla(i);
    reloj.Tic += pantalla.Actualizar;   // nunca se desuscribe
}
GC.Collect();
reloj.Disparar();
Console.WriteLine($"Suscriptores que siguen vivos: {reloj.Suscriptores}");

class Reloj
{
    public event Action? Tic;
    public int Suscriptores => Tic?.GetInvocationList().Length ?? 0;
    public void Disparar() => Tic?.Invoke();
}

class Pantalla(int id)
{
    public void Actualizar() => Console.WriteLine($"Pantalla {id} sigue recibiendo eventos");
}
