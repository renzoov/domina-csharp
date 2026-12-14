namespace Inspeccion;

public record Metodo(string Nombre, int TamanoIL);

// Clase: «clase», «struct», «interfaz» o «enum».
public record Tipo(string Nombre, string Clase, IReadOnlyList<Metodo> Metodos);

// Una instrucción de IL: «IL_0004: br.s IL_000e».
public record Instruccion(int Offset, string Codigo, string? Operando)
{
    public override string ToString() => Operando is null ? $"{Inspector.Etiqueta(Offset)}: {Codigo}" : $"{Inspector.Etiqueta(Offset)}: {Codigo} {Operando}";
}

// Un método que llama a algo que Native AOT no puede resolver de antemano.
public record Aviso(string Metodo, string Llama);
