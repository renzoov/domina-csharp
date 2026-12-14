using System.Reflection;
using System.Reflection.Emit;

namespace Inspeccion;

// Todos los códigos de IL, sacados de System.Reflection.Emit.OpCodes. Los de dos bytes empiezan con 0xFE.
public static class TablaDeOpCodes
{
    private static readonly Dictionary<ushort, OpCode> PorValor = typeof(OpCodes)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Select(campo => (OpCode)campo.GetValue(null)!)
        .ToDictionary(codigo => (ushort)codigo.Value);

    public static OpCode Buscar(ushort valor) =>
        PorValor.TryGetValue(valor, out var codigo) ? codigo : throw new BadImageFormatException($"código de IL desconocido: 0x{valor:X}");
}
