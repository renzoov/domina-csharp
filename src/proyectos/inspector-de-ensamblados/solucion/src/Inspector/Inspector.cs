using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

namespace Inspeccion;

public sealed class Inspector : IDisposable
{
    private readonly PEReader _pe;
    private readonly MetadataReader _md;

    public Inspector(string ruta)
    {
        _pe = new PEReader(File.OpenRead(ruta));
        bool esNet;
        try { esNet = _pe.HasMetadata; } catch (BadImageFormatException) { esNet = false; }
        if (!esNet)
        {
            _pe.Dispose();
            throw new BadImageFormatException($"{Path.GetFileName(ruta)} no es un ensamblado .NET");
        }
        _md = _pe.GetMetadataReader();
    }

    public void Dispose() => _pe.Dispose();

    public static string Etiqueta(int offset) => $"IL_{offset:x4}";

    // ---------- Tarea 1: el ensamblado ----------

    public string Nombre => _md.GetString(_md.GetAssemblyDefinition().Name);

    public Version Version => _md.GetAssemblyDefinition().Version;

    public IReadOnlyList<string> Referencias =>
        [.. _md.AssemblyReferences.Select(h => _md.GetString(_md.GetAssemblyReference(h).Name)).Order(StringComparer.Ordinal)];

    // ---------- Tarea 2: tipos y métodos ----------

    public IReadOnlyList<Tipo> Tipos() =>
    [
        .. _md.TypeDefinitions
            .Select(_md.GetTypeDefinition)
            .Where(t => t.GetDeclaringType().IsNil && !_md.GetString(t.Name).Contains('<'))
            .Select(t => new Tipo(NombreDe(t), ClaseDe(t), [.. MetodosDe(t)]))
            .OrderBy(t => t.Nombre, StringComparer.Ordinal),
    ];

    private string ClaseDe(TypeDefinition t)
    {
        if ((t.Attributes & TypeAttributes.Interface) != 0) return "interfaz";
        return NombreDeTipo(t.BaseType) switch
        {
            "System.Enum" => "enum",
            "System.ValueType" => "struct",
            _ => "clase",
        };
    }

    private IEnumerable<Metodo> MetodosDe(TypeDefinition t) =>
        t.GetMethods()
            .Select(_md.GetMethodDefinition)
            .Where(m => !_md.GetString(m.Name).Contains('<'))
            .Select(m => new Metodo(_md.GetString(m.Name), m.RelativeVirtualAddress == 0 ? 0 : _pe.GetMethodBody(m.RelativeVirtualAddress).Size));

    // ---------- Tarea 3: el IL ----------

    public IReadOnlyList<Instruccion> IL(string tipo, string metodo)
    {
        var definicion = _md.TypeDefinitions.Select(_md.GetTypeDefinition).FirstOrDefault(t => NombreDe(t) == tipo);
        var handle = definicion.GetMethods().FirstOrDefault(h => _md.GetString(_md.GetMethodDefinition(h).Name) == metodo);
        if (handle.IsNil) throw new ArgumentException($"No encontré {tipo}.{metodo}");
        int rva = _md.GetMethodDefinition(handle).RelativeVirtualAddress;
        return rva == 0 ? [] : Decodificar(_pe.GetMethodBody(rva).GetILReader());
    }

    private List<Instruccion> Decodificar(BlobReader il)
    {
        var lista = new List<Instruccion>();
        var inv = CultureInfo.InvariantCulture;
        while (il.RemainingBytes > 0)
        {
            int offset = il.Offset;
            byte primero = il.ReadByte();
            var codigo = TablaDeOpCodes.Buscar(primero == 0xFE ? (ushort)(0xFE00 | il.ReadByte()) : primero);

            string? operando;
            switch (codigo.OperandType)
            {
                case OperandType.InlineNone: operando = null; break;
                // Los saltos son relativos al final de la instrucción: después de leerlos, il.Offset es ese final.
                case OperandType.ShortInlineBrTarget: { int salto = il.ReadSByte(); operando = Etiqueta(il.Offset + salto); break; }
                case OperandType.InlineBrTarget: { int salto = il.ReadInt32(); operando = Etiqueta(il.Offset + salto); break; }
                case OperandType.ShortInlineI: operando = codigo == OpCodes.Ldc_I4_S ? il.ReadSByte().ToString(inv) : il.ReadByte().ToString(inv); break;
                case OperandType.ShortInlineVar: operando = il.ReadByte().ToString(inv); break;
                case OperandType.InlineVar: operando = il.ReadUInt16().ToString(inv); break;
                case OperandType.InlineI: operando = il.ReadInt32().ToString(inv); break;
                case OperandType.InlineI8: operando = il.ReadInt64().ToString(inv); break;
                case OperandType.ShortInlineR: operando = il.ReadSingle().ToString(inv); break;
                case OperandType.InlineR: operando = il.ReadDouble().ToString(inv); break;
                case OperandType.InlineString: operando = $"\"{_md.GetUserString(MetadataTokens.UserStringHandle(il.ReadInt32() & 0xFFFFFF))}\""; break;
                case OperandType.InlineSwitch:
                {
                    var saltos = new int[il.ReadInt32()];
                    for (int i = 0; i < saltos.Length; i++) saltos[i] = il.ReadInt32();
                    int fin = il.Offset;
                    operando = $"({string.Join(", ", saltos.Select(s => Etiqueta(fin + s)))})";
                    break;
                }
                default: operando = NombreDeToken(il.ReadInt32()); break;
            }
            lista.Add(new Instruccion(offset, codigo.Name!, operando));
        }
        return lista;
    }

    // ---------- Tarea 4: tokens con nombre ----------

    public string NombreDeToken(int token) => NombreDeEntidad(MetadataTokens.EntityHandle(token));

    private string NombreDeEntidad(EntityHandle h) => h.Kind switch
    {
        HandleKind.MethodDefinition => Miembro(_md.GetMethodDefinition((MethodDefinitionHandle)h) is var m ? (m.GetDeclaringType(), m.Name) : default),
        HandleKind.FieldDefinition => Miembro(_md.GetFieldDefinition((FieldDefinitionHandle)h) is var f ? (f.GetDeclaringType(), f.Name) : default),
        HandleKind.MemberReference => _md.GetMemberReference((MemberReferenceHandle)h) is var r ? $"{NombreDeTipo(r.Parent)}.{_md.GetString(r.Name)}" : "",
        HandleKind.MethodSpecification => NombreDeEntidad(_md.GetMethodSpecification((MethodSpecificationHandle)h).Method),
        HandleKind.TypeDefinition or HandleKind.TypeReference or HandleKind.TypeSpecification => NombreDeTipo(h),
        _ => $"0x{MetadataTokens.GetToken(h):X8}",
    };

    private string Miembro((TypeDefinitionHandle Tipo, StringHandle Nombre) m) => $"{NombreDeTipo(m.Tipo)}.{_md.GetString(m.Nombre)}";

    // ---------- Tarea 5: lo que Native AOT no perdona ----------

    private static readonly string[] Peligrosos =
    [
        "System.Activator.CreateInstance",
        "System.Type.GetType",
        "System.Type.MakeGenericType",
        "System.Reflection.Assembly.Load",
        "System.Reflection.Assembly.LoadFrom",
        // Generar IL mientras corre: con AOT no hay JIT que lo compile.
        "System.Reflection.Emit.DynamicMethod..ctor",
        "System.Reflection.Emit.AssemblyBuilder.DefineDynamicAssembly",
    ];

    public IReadOnlyList<Aviso> ProblemasParaAot()
    {
        var avisos = new List<Aviso>();
        foreach (var t in _md.TypeDefinitions.Select(_md.GetTypeDefinition))
            foreach (var m in t.GetMethods().Select(_md.GetMethodDefinition).Where(m => m.RelativeVirtualAddress != 0))
                foreach (var i in Decodificar(_pe.GetMethodBody(m.RelativeVirtualAddress).GetILReader()))
                    if (i.Codigo is "call" or "callvirt" or "newobj" && Peligrosos.Contains(i.Operando))
                        avisos.Add(new Aviso($"{NombreDe(t)}.{_md.GetString(m.Name)}", i.Operando!));
        return avisos;
    }

    // ---------- Ya hecho: el nombre de un tipo ----------

    private string NombreDe(TypeDefinition t) => Completo(_md.GetString(t.Namespace), _md.GetString(t.Name));

    private static string Completo(string espacio, string nombre) => espacio.Length == 0 ? nombre : $"{espacio}.{nombre}";

    // Un tipo puede estar definido acá (TypeDefinition), en otro ensamblado (TypeReference) o ser
    // un genérico con sus argumentos (TypeSpecification, como List<int>): de este último, el nombre del genérico.
    public string NombreDeTipo(EntityHandle h)
    {
        if (h.IsNil) return "";
        switch (h.Kind)
        {
            case HandleKind.TypeDefinition:
                return NombreDe(_md.GetTypeDefinition((TypeDefinitionHandle)h));
            case HandleKind.TypeReference:
                var r = _md.GetTypeReference((TypeReferenceHandle)h);
                return Completo(_md.GetString(r.Namespace), _md.GetString(r.Name));
            case HandleKind.TypeSpecification:
                var firma = _md.GetBlobReader(_md.GetTypeSpecification((TypeSpecificationHandle)h).Signature);
                if (firma.ReadSignatureTypeCode() == SignatureTypeCode.GenericTypeInstance)
                {
                    firma.ReadSignatureTypeCode();
                    return NombreDeTipo(firma.ReadTypeHandle());
                }
                return "(tipo)";
            default:
                return "";
        }
    }
}
