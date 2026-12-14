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
    // El nombre y la versión salen de la definición del ensamblado; las referencias, ordenadas.

    public string Nombre => throw new NotImplementedException(); // TODO

    public Version Version => throw new NotImplementedException(); // TODO

    public IReadOnlyList<string> Referencias => throw new NotImplementedException(); // TODO

    // ---------- Tarea 2: tipos y métodos ----------
    // Los tipos de primer nivel (no anidados), sin los que inventa el compilador (los que tienen «<»
    // en el nombre), ordenados por nombre. De cada método, el tamaño de su IL (0 si no tiene cuerpo).

    public IReadOnlyList<Tipo> Tipos()
    {
        // TODO
        throw new NotImplementedException();
    }

    // ---------- Tarea 3: el IL ----------
    // Decodifica el cuerpo del método, instrucción por instrucción. Los operandos que son tokens
    // (métodos, campos, tipos) pásalos por NombreDeToken.

    public IReadOnlyList<Instruccion> IL(string tipo, string metodo)
    {
        // TODO
        throw new NotImplementedException();
    }

    // ---------- Tarea 4: tokens con nombre ----------
    // Un token apunta a una fila de una tabla de metadatos: devuelve «Tipo.Miembro» o el nombre del tipo.

    public string NombreDeToken(int token)
    {
        // TODO: por ahora, solo el número.
        return $"0x{token:X8}";
    }

    // ---------- Tarea 5: lo que Native AOT no perdona ----------
    // Cada call, callvirt o newobj a uno de estos, en cualquier método.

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
        // TODO
        throw new NotImplementedException();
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
