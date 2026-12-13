Task<string> lima = Consultar("servidor Lima", 250);
Task<string> miami = Consultar("servidor Miami", 100);

// Usa la respuesta del que conteste primero
Task<string> primera = await Task.WhenAny(lima, miami);
string respuesta = await primera;

Console.WriteLine($"Respuesta de {respuesta}");

static async Task<string> Consultar(string servidor, int ms)
{
    await Task.Delay(ms);
    return servidor;
}
