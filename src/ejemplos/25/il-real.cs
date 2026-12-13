using System.Reflection;
using System.Reflection.Emit;

Il.Mostrar(typeof(Ejemplos).GetMethod("SumarHasta")!);
Console.WriteLine();
Il.Mostrar(typeof(Ejemplos).GetMethod("Saludar")!);
Console.WriteLine();
Il.Mostrar(typeof(Ejemplos).GetMethod("Empaquetar")!);

static class Ejemplos
{
    public static int SumarHasta(int n)
    {
        int total = 0;
        for (int i = 1; i <= n; i++)
            total += i;
        return total;
    }

    public static void Saludar(string nombre) => Console.WriteLine("Hola, " + nombre);

    public static object Empaquetar(int x) => new List<object> { x };
}

// Un desensamblador mínimo: lee los bytes de IL de un método y los traduce a nombres
static class Il
{
    static readonly Dictionary<short, OpCode> codigos = typeof(OpCodes)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Select(f => (OpCode)f.GetValue(null)!)
        .ToDictionary(o => o.Value);

    public static void Mostrar(MethodInfo m)
    {
        byte[] il = m.GetMethodBody()!.GetILAsByteArray()!;
        Console.WriteLine($"{m.Name}: {il.Length} bytes de IL → {Convert.ToHexString(il)}");
        for (int i = 0; i < il.Length;)
        {
            int inicio = i;
            short valor = il[i] == 0xFE ? (short)(0xFE00 | il[++i]) : il[i];
            i++;
            OpCode op = codigos[valor];
            string arg = op.OperandType switch
            {
                OperandType.ShortInlineBrTarget => $"IL_{i + 1 + (sbyte)il[i]:X4}",
                OperandType.ShortInlineI or OperandType.ShortInlineVar => il[i].ToString(),
                OperandType.InlineI => BitConverter.ToInt32(il, i).ToString(),
                OperandType.InlineMethod or OperandType.InlineField or OperandType.InlineType or OperandType.InlineString or OperandType.InlineTok
                    => Resolver(m.Module, BitConverter.ToInt32(il, i)),
                OperandType.InlineBrTarget => $"IL_{i + 4 + BitConverter.ToInt32(il, i):X4}",
                _ => "",
            };
            i += op.OperandType switch
            {
                OperandType.InlineNone => 0,
                OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
                OperandType.InlineVar => 2,
                OperandType.InlineI8 or OperandType.InlineR => 8,
                _ => 4,
            };
            Console.WriteLine($"  IL_{inicio:X4}: {op.Name,-10} {arg}");
        }
    }

    static string Resolver(Module modulo, int token)
    {
        try
        {
            return modulo.ResolveMember(token) switch
            {
                MethodBase mb => $"{mb.DeclaringType?.Name}.{mb.Name}",
                FieldInfo f => $"{f.DeclaringType?.Name}.{f.Name}",
                Type t => t.Name,
                var x => x?.ToString() ?? "",
            };
        }
        catch { return $"\"{modulo.ResolveString(token)}\""; }
    }
}
