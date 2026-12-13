// Antes de las uniones: una jerarquía de clases para «el resultado de buscar un usuario».
Resultado r = Buscar(7);
string texto = r switch
{
    Encontrado e => $"Hola, {e.Nombre}",
    NoExiste => "No existe",
    Bloqueado b => $"Bloqueado hasta {b.Hasta}",
    _ => "?",   // obligatorio: cualquiera podría heredar de Resultado
};
Console.WriteLine(texto);

Resultado Buscar(int id) => id switch
{
    1 => new Encontrado("Ada"),
    7 => new Bloqueado("mañana"),
    _ => new NoExiste(),
};

abstract record Resultado;
record Encontrado(string Nombre) : Resultado;
record NoExiste : Resultado;
record Bloqueado(string Hasta) : Resultado;
