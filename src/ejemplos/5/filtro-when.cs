int[] codigos = [404, 500, 503, 401];
foreach (int c in codigos)
{
    try
    {
        throw new ErrorHttp(c);
    }
    catch (ErrorHttp e) when (e.Codigo >= 500)
    {
        Console.WriteLine($"{e.Codigo}: error del servidor, reintento");
    }
    catch (ErrorHttp e) when (e.Codigo == 401)
    {
        Console.WriteLine($"{e.Codigo}: hay que iniciar sesión");
    }
    catch (ErrorHttp e)
    {
        Console.WriteLine($"{e.Codigo}: error del cliente");
    }
}

class ErrorHttp(int codigo) : Exception($"HTTP {codigo}")
{
    public int Codigo { get; } = codigo;
}
