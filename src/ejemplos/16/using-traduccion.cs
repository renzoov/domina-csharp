// using (var r = new Recurso()) { r.Usar(); } se traduce a:
Recurso r = new Recurso();
try
{
    r.Usar();
}
finally
{
    r?.Dispose();
}

class Recurso : IDisposable
{
    public void Usar() => Console.WriteLine("usando");
    public void Dispose() => Console.WriteLine("liberado");
}
