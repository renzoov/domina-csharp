using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

// Rayos C#: el árbol de sintaxis y el IL del código del alumno, para la página /rayos.
// El IL se desensambla aquí mismo con System.Reflection.Metadata (que Roslyn ya trae): no hace falta
// cargar ILSpy ni ninguna otra librería.
public static partial class Compilador
{
    const int MaxNodos = 4000;

    [JSExport]
    public static string Rayos(string codigo)
    {
        var res = new ResultadoRayos();
        var compilacion = Compilar(codigo);
        var arbol = compilacion.SyntaxTrees.First(t => t.FilePath == "Program.cs");

        int nodos = 0;
        res.Arbol = Nodo(arbol.GetRoot(), ref nodos);
        res.ArbolRecortado = nodos >= MaxNodos;

        using var ms = new MemoryStream();
        var emitido = compilacion.Emit(ms);
        var r = new Resultado();
        Agregar(r, emitido.Diagnostics);
        res.Diagnosticos = r.Diagnosticos;
        res.Compilo = emitido.Success;
        if (emitido.Success)
        {
            ms.Position = 0;
            res.Il = Desensamblar(ms);
        }
        return JsonSerializer.Serialize(res, ContextoRayos.Default.ResultadoRayos);
    }

    static NodoSintaxis Nodo(SyntaxNodeOrToken n, ref int cuenta)
    {
        cuenta++;
        var span = n.Span;
        var lineas = n.SyntaxTree!.GetLineSpan(span);
        var nodo = new NodoSintaxis
        {
            K = n.Kind().ToString(),
            T = n.IsToken ? n.AsToken().Text : null,
            L = lineas.StartLinePosition.Line + 1,
            C = lineas.StartLinePosition.Character + 1,
            Lf = lineas.EndLinePosition.Line + 1,
            Cf = lineas.EndLinePosition.Character + 1,
        };
        if (n.IsNode)
        {
            foreach (var hijo in n.AsNode()!.ChildNodesAndTokens())
            {
                if (cuenta >= MaxNodos) break;
                (nodo.H ??= new()).Add(Nodo(hijo, ref cuenta));
            }
        }
        return nodo;
    }

    // ───────────────────────── Desensamblador de IL ─────────────────────────

    static readonly Dictionary<short, OpCode> codigos = typeof(OpCodes)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Select(f => (OpCode)f.GetValue(null)!)
        .ToDictionary(o => o.Value);

    static string Desensamblar(Stream pe)
    {
        using var lector = new PEReader(pe);
        var md = lector.GetMetadataReader();
        var tipos = new NombresDeTipos(md);
        var sb = new StringBuilder();

        foreach (var hTipo in md.TypeDefinitions)
        {
            var tipo = md.GetTypeDefinition(hTipo);
            var nombre = tipos.NombreDef(hTipo);
            if (nombre == "<Module>") continue;

            sb.Append(".class ").Append(Visibilidad(tipo.Attributes)).Append(nombre);
            if (!tipo.BaseType.IsNil) sb.Append("\n       extends ").Append(tipos.Nombre(tipo.BaseType));
            var interfaces = tipo.GetInterfaceImplementations().Select(i => tipos.Nombre(md.GetInterfaceImplementation(i).Interface)).ToList();
            if (interfaces.Count > 0) sb.Append("\n       implements ").Append(string.Join(", ", interfaces));
            sb.Append("\n{\n");

            foreach (var hCampo in tipo.GetFields())
            {
                var campo = md.GetFieldDefinition(hCampo);
                var t = campo.DecodeSignature(tipos, null);
                sb.Append("  .field ").Append((campo.Attributes & FieldAttributes.Static) != 0 ? "static " : "")
                  .Append(t).Append(' ').Append(md.GetString(campo.Name)).Append('\n');
            }
            if (tipo.GetFields().Count > 0) sb.Append('\n');

            foreach (var hMetodo in tipo.GetMethods())
            {
                var metodo = md.GetMethodDefinition(hMetodo);
                var firma = metodo.DecodeSignature(tipos, null);
                var nombreM = md.GetString(metodo.Name);
                var parametros = metodo.GetParameters().Select(p => md.GetParameter(p)).Where(p => p.SequenceNumber > 0)
                    .OrderBy(p => p.SequenceNumber).Select(p => md.GetString(p.Name)).ToList();
                var args = firma.ParameterTypes.Select((t, i) => i < parametros.Count && parametros[i].Length > 0 ? $"{t} {parametros[i]}" : t);

                sb.Append("  .method ").Append((metodo.Attributes & MethodAttributes.Static) != 0 ? "static " : "")
                  .Append(firma.ReturnType).Append(' ').Append(nombreM).Append('(').Append(string.Join(", ", args)).Append(")\n  {\n");

                if (metodo.RelativeVirtualAddress != 0)
                {
                    var cuerpo = lector.GetMethodBody(metodo.RelativeVirtualAddress);
                    sb.Append("    // ").Append(cuerpo.GetILBytes()!.Length).Append(" bytes de IL, pila máxima ").Append(cuerpo.MaxStack).Append('\n');
                    if (!cuerpo.LocalSignature.IsNil)
                    {
                        var locales = md.GetStandaloneSignature(cuerpo.LocalSignature).DecodeLocalSignature(tipos, null);
                        sb.Append("    .locals init (").Append(string.Join(", ", locales.Select((t, i) => $"[{i}] {t}"))).Append(")\n");
                    }
                    Instrucciones(sb, cuerpo, md, tipos);
                }
                sb.Append("  }\n\n");
            }
            if (sb[^2] == '\n') sb.Length--;
            sb.Append("}\n\n");
        }
        return sb.ToString().TrimEnd() + "\n";
    }

    static string Visibilidad(TypeAttributes a) =>
        (a & TypeAttributes.VisibilityMask) switch
        {
            TypeAttributes.Public or TypeAttributes.NestedPublic => "public ",
            TypeAttributes.NestedPrivate => "nested private ",
            TypeAttributes.NestedAssembly => "nested assembly ",
            _ => "private ",
        } + ((a & TypeAttributes.Abstract) != 0 && (a & TypeAttributes.Sealed) != 0 ? "abstract sealed " :
             (a & TypeAttributes.Abstract) != 0 ? "abstract " : (a & TypeAttributes.Sealed) != 0 ? "sealed " : "");

    static void Instrucciones(StringBuilder sb, MethodBodyBlock cuerpo, MetadataReader md, NombresDeTipos tipos)
    {
        var il = cuerpo.GetILReader();
        var regiones = cuerpo.ExceptionRegions;
        while (il.RemainingBytes > 0)
        {
            int pos = il.Offset;
            foreach (var r in regiones)
            {
                if (r.TryOffset == pos) sb.Append("    .try {\n");
                if (r.HandlerOffset == pos)
                    sb.Append("    } ").Append(r.Kind switch
                    {
                        ExceptionRegionKind.Catch => "catch " + tipos.Nombre(r.CatchType),
                        ExceptionRegionKind.Finally => "finally",
                        ExceptionRegionKind.Filter => "filter",
                        _ => "fault",
                    }).Append(" {\n");
            }

            short valor = il.ReadByte();
            if (valor == 0xFE) valor = unchecked((short)(0xFE00 | il.ReadByte()));
            var op = codigos[valor];
            sb.Append("    IL_").Append(pos.ToString("X4")).Append(": ").Append(op.Name);

            string? operando = op.OperandType switch
            {
                OperandType.InlineNone => null,
                OperandType.ShortInlineBrTarget => "IL_" + (il.ReadSByte() + il.Offset).ToString("X4"),
                OperandType.InlineBrTarget => "IL_" + (il.ReadInt32() + il.Offset).ToString("X4"),
                OperandType.ShortInlineI => op == OpCodes.Ldc_I4_S ? il.ReadSByte().ToString() : il.ReadByte().ToString(),
                OperandType.ShortInlineVar => il.ReadByte().ToString(),
                OperandType.InlineVar => il.ReadUInt16().ToString(),
                OperandType.InlineI => il.ReadInt32().ToString(),
                OperandType.InlineI8 => il.ReadInt64().ToString(),
                OperandType.ShortInlineR => il.ReadSingle().ToString(System.Globalization.CultureInfo.InvariantCulture),
                OperandType.InlineR => il.ReadDouble().ToString(System.Globalization.CultureInfo.InvariantCulture),
                OperandType.InlineString => "\"" + md.GetUserString(MetadataTokens.UserStringHandle(il.ReadInt32() & 0xFFFFFF))
                                                     .Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n") + "\"",
                OperandType.InlineSwitch => Switch(ref il),
                _ => Token(md, tipos, MetadataTokens.EntityHandle(il.ReadInt32())),
            };
            if (operando is not null) sb.Append(new string(' ', Math.Max(1, 11 - op.Name!.Length))).Append(operando);
            sb.Append('\n');

            foreach (var r in regiones)
                if (r.HandlerOffset + r.HandlerLength == il.Offset) sb.Append("    }\n");
        }
    }

    static string Switch(ref BlobReader il)
    {
        int n = il.ReadInt32();
        var saltos = new int[n];
        for (int i = 0; i < n; i++) saltos[i] = il.ReadInt32();
        int fin = il.Offset;
        return "(" + string.Join(", ", saltos.Select(s => "IL_" + (fin + s).ToString("X4"))) + ")";
    }

    static string Token(MetadataReader md, NombresDeTipos tipos, EntityHandle h)
    {
        switch (h.Kind)
        {
            case HandleKind.MethodDefinition:
            {
                var m = md.GetMethodDefinition((MethodDefinitionHandle)h);
                var f = m.DecodeSignature(tipos, null);
                return $"{f.ReturnType} {tipos.NombreDef(m.GetDeclaringType())}::{md.GetString(m.Name)}({string.Join(", ", f.ParameterTypes)})";
            }
            case HandleKind.MemberReference:
            {
                var m = md.GetMemberReference((MemberReferenceHandle)h);
                var duenio = tipos.Nombre(m.Parent, alias: false);
                if (m.GetKind() == MemberReferenceKind.Field)
                    return $"{m.DecodeFieldSignature(tipos, null)} {duenio}::{md.GetString(m.Name)}";
                var f = m.DecodeMethodSignature(tipos, null);
                return $"{(f.Header.IsInstance ? "instance " : "")}{f.ReturnType} {duenio}::{md.GetString(m.Name)}({string.Join(", ", f.ParameterTypes)})";
            }
            case HandleKind.MethodSpecification:
            {
                var s = md.GetMethodSpecification((MethodSpecificationHandle)h);
                var args = s.DecodeSignature(tipos, null);
                var baseM = Token(md, tipos, s.Method);
                int par = baseM.IndexOf('(');
                return baseM[..par] + "<" + string.Join(", ", args) + ">" + baseM[par..];
            }
            case HandleKind.FieldDefinition:
            {
                var c = md.GetFieldDefinition((FieldDefinitionHandle)h);
                return $"{c.DecodeSignature(tipos, null)} {tipos.NombreDef(c.GetDeclaringType())}::{md.GetString(c.Name)}";
            }
            case HandleKind.TypeDefinition:
            case HandleKind.TypeReference:
            case HandleKind.TypeSpecification:
                return tipos.Nombre(h);
            default:
                return $"token 0x{MetadataTokens.GetToken(h):X8}";
        }
    }

    /// <summary>Convierte firmas de tipos en texto, con los alias de C# para los primitivos.</summary>
    sealed class NombresDeTipos(MetadataReader md) : ISignatureTypeProvider<string, object?>
    {
        public string Nombre(EntityHandle h, bool alias = true) => h.Kind switch
        {
            HandleKind.TypeDefinition => NombreDef((TypeDefinitionHandle)h),
            HandleKind.TypeReference => NombreRef((TypeReferenceHandle)h, alias),
            HandleKind.TypeSpecification => md.GetTypeSpecification((TypeSpecificationHandle)h).DecodeSignature(this, null),
            _ => "?",
        };

        public string NombreDef(TypeDefinitionHandle h)
        {
            var t = md.GetTypeDefinition(h);
            var n = md.GetString(t.Name);
            var envolvente = t.GetDeclaringType();
            if (!envolvente.IsNil) return NombreDef(envolvente) + "/" + n;
            var ns = md.GetString(t.Namespace);
            return ns.Length > 0 ? ns + "." + n : n;
        }

        string NombreRef(TypeReferenceHandle h, bool alias = true)
        {
            var t = md.GetTypeReference(h);
            var n = md.GetString(t.Name);
            if (t.ResolutionScope.Kind == HandleKind.TypeReference) return NombreRef((TypeReferenceHandle)t.ResolutionScope) + "/" + n;
            var ns = md.GetString(t.Namespace);
            var completo = ns.Length > 0 ? ns + "." + n : n;
            return alias ? Alias(completo) ?? completo : completo;
        }

        static string? Alias(string n) => n switch
        {
            "System.Object" => "object", "System.String" => "string", "System.Void" => "void", "System.Boolean" => "bool",
            "System.Int32" => "int32", "System.Int64" => "int64", "System.Double" => "float64", "System.Char" => "char",
            _ => null,
        };

        public string GetPrimitiveType(PrimitiveTypeCode t) => t switch
        {
            PrimitiveTypeCode.Void => "void", PrimitiveTypeCode.Boolean => "bool", PrimitiveTypeCode.Char => "char",
            PrimitiveTypeCode.SByte => "int8", PrimitiveTypeCode.Byte => "uint8", PrimitiveTypeCode.Int16 => "int16",
            PrimitiveTypeCode.UInt16 => "uint16", PrimitiveTypeCode.Int32 => "int32", PrimitiveTypeCode.UInt32 => "uint32",
            PrimitiveTypeCode.Int64 => "int64", PrimitiveTypeCode.UInt64 => "uint64", PrimitiveTypeCode.Single => "float32",
            PrimitiveTypeCode.Double => "float64", PrimitiveTypeCode.String => "string", PrimitiveTypeCode.Object => "object",
            PrimitiveTypeCode.IntPtr => "native int", PrimitiveTypeCode.UIntPtr => "native uint",
            PrimitiveTypeCode.TypedReference => "typedref", _ => t.ToString(),
        };
        public string GetTypeFromDefinition(MetadataReader r, TypeDefinitionHandle h, byte k) => NombreDef(h);
        public string GetTypeFromReference(MetadataReader r, TypeReferenceHandle h, byte k) => NombreRef(h);
        public string GetTypeFromSpecification(MetadataReader r, object? c, TypeSpecificationHandle h, byte k) => Nombre(h);
        public string GetSZArrayType(string e) => e + "[]";
        public string GetArrayType(string e, ArrayShape s) => e + "[" + new string(',', s.Rank - 1) + "]";
        public string GetByReferenceType(string e) => e + "&";
        public string GetPointerType(string e) => e + "*";
        public string GetPinnedType(string e) => e + " pinned";
        public string GetGenericInstantiation(string g, ImmutableArray<string> a) => g + "<" + string.Join(", ", a) + ">";
        public string GetGenericTypeParameter(object? c, int i) => "!" + i;
        public string GetGenericMethodParameter(object? c, int i) => "!!" + i;
        public string GetFunctionPointerType(MethodSignature<string> s) => "method " + s.ReturnType + " *(" + string.Join(", ", s.ParameterTypes) + ")";
        public string GetModifiedType(string m, string t, bool req) => t;
    }
}

public class NodoSintaxis
{
    /// <summary>SyntaxKind</summary>
    public string K { get; set; } = "";
    /// <summary>Texto, solo en los tokens</summary>
    public string? T { get; set; }
    public int L { get; set; }
    public int C { get; set; }
    public int Lf { get; set; }
    public int Cf { get; set; }
    /// <summary>Hijos</summary>
    public List<NodoSintaxis>? H { get; set; }
}

public class ResultadoRayos
{
    public bool Compilo { get; set; }
    public List<Diagnostico> Diagnosticos { get; set; } = new();
    public NodoSintaxis? Arbol { get; set; }
    public bool ArbolRecortado { get; set; }
    public string? Il { get; set; }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(ResultadoRayos))]
partial class ContextoRayos : JsonSerializerContext { }
