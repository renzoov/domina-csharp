using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

// Autocompletado del editor. Usa solo el SemanticModel de Roslyn (LookupSymbols), que el motor ya trae:
// el CompletionService de Roslyn está en Microsoft.CodeAnalysis.Features y sumaría varios MB al motor.
//
// Tres contextos:
//   expr.▮          miembros del tipo de expr (y métodos de extensión, como los de LINQ)
//   Tipo.▮ / Ns.▮   miembros estáticos del tipo o lo que hay dentro del espacio de nombres
//   ▮               todo lo visible en ese punto + palabras clave
public static partial class Compilador
{
    static readonly string[] PalabrasClave =
    {
        "abstract", "as", "async", "await", "base", "bool", "break", "byte", "case", "catch", "char", "checked",
        "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "dynamic", "else", "enum",
        "event", "explicit", "extern", "false", "finally", "fixed", "float", "for", "foreach", "get", "goto", "if",
        "implicit", "in", "init", "int", "interface", "internal", "is", "lock", "long", "nameof", "namespace", "new",
        "not", "null", "object", "operator", "out", "override", "params", "partial", "private", "protected", "public",
        "readonly", "record", "ref", "required", "return", "sbyte", "sealed", "set", "short", "sizeof", "stackalloc",
        "static", "string", "struct", "switch", "this", "throw", "true", "try", "typeof", "uint", "ulong", "union",
        "unchecked", "unsafe", "ushort", "using", "var", "virtual", "void", "volatile", "when", "where", "while",
        "with", "yield", "and", "or", "field", "extension", "file", "scoped", "unmanaged", "notnull", "value",
    };

    // Firma corta: «List<int>.Add(int item)» se ve como «void Add(int item)».
    static readonly SymbolDisplayFormat FormatoDetalle = new(
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameOnly,
        genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
        memberOptions: SymbolDisplayMemberOptions.IncludeParameters | SymbolDisplayMemberOptions.IncludeType,
        parameterOptions: SymbolDisplayParameterOptions.IncludeType | SymbolDisplayParameterOptions.IncludeName
                          | SymbolDisplayParameterOptions.IncludeParamsRefOut | SymbolDisplayParameterOptions.IncludeDefaultValue,
        miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes
                              | SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    /// <summary>
    /// Sugerencias para la palabra que empieza en <paramref name="posicion"/>.
    /// <paramref name="inicial"/> es la primera letra ya escrita (o vacío): sin «expr.» delante,
    /// filtra por ella para no mandar miles de nombres al navegador.
    /// </summary>
    [JSExport]
    public static string Completar(string codigo, int posicion, string inicial) =>
        CompletarEn(Compilar(codigo), "Program.cs", posicion, inicial);

    /// <summary>Como Completar, en uno de los archivos de un proyecto (ve las clases de los demás).</summary>
    [JSExport]
    public static string CompletarArchivos(string archivosJson, string archivo, int posicion, string inicial) =>
        CompletarEn(CompilarArchivos(LeerArchivos(archivosJson)), archivo, posicion, inicial);

    static string CompletarEn(CSharpCompilation compilacion, string archivo, int posicion, string inicial)
    {
        var res = new ResultadoCompletar();
        var arbol = compilacion.SyntaxTrees.FirstOrDefault(t => t.FilePath == archivo);
        if (arbol is null) return Json(res);
        var raiz = arbol.GetRoot();
        posicion = Math.Clamp(posicion, 0, raiz.FullSpan.End);

        // Dentro de un comentario, una cadena o un carácter no se sugiere nada.
        if (EnTextoLibre(raiz, posicion)) return Json(res);

        var modelo = compilacion.GetSemanticModel(arbol);
        var anterior = posicion > 0 ? raiz.FindToken(posicion - 1) : default;
        IEnumerable<ISymbol> simbolos;

        // Tras «..» (rangos) o un punto que Roslyn no ve como acceso a miembro, nada.
        if (posicion > 0 && arbol.GetText()[posicion - 1] == '.' && !anterior.IsKind(SyntaxKind.DotToken))
            return Json(res);

        if (anterior.IsKind(SyntaxKind.DotToken) && anterior.Span.End == posicion
            && Izquierda(anterior.Parent) is { } izquierda)
        {
            res.Miembros = true;
            simbolos = Miembros(modelo, izquierda, posicion);
        }
        else if (anterior.IsKind(SyntaxKind.DotToken) && anterior.Span.End == posicion)
        {
            return Json(res); // un punto que no sigue a una expresión (p. ej. «1.»)
        }
        else
        {
            var despuesDeNew = anterior.IsKind(SyntaxKind.NewKeyword);
            var enUsing = anterior.Parent is UsingDirectiveSyntax;
            simbolos = despuesDeNew || enUsing
                ? modelo.LookupNamespacesAndTypes(posicion).Where(s => !enUsing || s is INamespaceSymbol)
                : modelo.LookupSymbols(posicion);
            if (!despuesDeNew && !enUsing)
                foreach (var p in PalabrasClave)
                    if (Empieza(p, inicial))
                        res.Elementos.Add(new Elemento(p, "keyword", null, 0));
            simbolos = simbolos.Where(s => Empieza(s.Name, inicial));
        }


        // Las sobrecargas de un método se juntan en una sola sugerencia.
        foreach (var grupo in simbolos.Where(Visible).GroupBy(s => (s.Name, Clase(s))))
        {
            var primero = grupo.First();
            res.Elementos.Add(new Elemento(primero.Name, grupo.Key.Item2,
                Detalle(primero, modelo, posicion), grupo.Count() - 1));
        }
        return Json(res);
    }

    static string Json(ResultadoCompletar r) => JsonSerializer.Serialize(r, ContextoCompletar.Default.ResultadoCompletar);

    static bool Empieza(string nombre, string inicial) =>
        inicial.Length == 0 || nombre.StartsWith(inicial, StringComparison.OrdinalIgnoreCase);

    static bool EnTextoLibre(SyntaxNode raiz, int posicion)
    {
        if (posicion == 0) return false;
        var c = posicion - 1; // el carácter justo antes del cursor
        var trivia = raiz.FindTrivia(c);
        if (trivia.Span.Contains(c))
        {
            if (trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) || trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia))
                return true;
            if (trivia.IsKind(SyntaxKind.MultiLineCommentTrivia) || trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
                return !(trivia.Span.End == posicion && trivia.ToString().EndsWith("*/")); // tras «*/» ya no
        }
        var token = raiz.FindToken(c);
        if (!token.Span.Contains(c)) return false;
        return token.Kind() switch
        {
            SyntaxKind.StringLiteralToken or SyntaxKind.CharacterLiteralToken or SyntaxKind.Utf8StringLiteralToken
                or SyntaxKind.SingleLineRawStringLiteralToken or SyntaxKind.MultiLineRawStringLiteralToken =>
                // Justo después de la comilla de cierre ya no es texto.
                !(token.Span.End == posicion && token.Text.Length > 1 && token.Text[^1] is '"' or '\''),
            SyntaxKind.InterpolatedStringTextToken or SyntaxKind.InterpolatedStringStartToken
                or SyntaxKind.InterpolatedSingleLineRawStringStartToken
                or SyntaxKind.InterpolatedMultiLineRawStringStartToken => true,
            _ => false,
        };
    }

    /// <summary>Lo que está a la izquierda del punto: «lista» en «lista.» o en «lista?.».</summary>
    static SyntaxNode? Izquierda(SyntaxNode? padre) => padre switch
    {
        MemberAccessExpressionSyntax m => m.Expression,
        QualifiedNameSyntax q => q.Left,
        MemberBindingExpressionSyntax b => (b.Parent?.FirstAncestorOrSelf<ConditionalAccessExpressionSyntax>())?.Expression,
        _ => null,
    };

    static IEnumerable<ISymbol> Miembros(SemanticModel modelo, SyntaxNode izquierda, int posicion)
    {
        var info = modelo.GetSymbolInfo(izquierda);
        var simbolo = info.Symbol ?? info.CandidateSymbols.FirstOrDefault();

        if (simbolo is INamespaceSymbol ns)
        {
            // En «using System.▮» solo van espacios de nombres («using static» sí acepta tipos).
            var dentro = modelo.LookupNamespacesAndTypes(posicion, ns);
            return izquierda.FirstAncestorOrSelf<UsingDirectiveSyntax>() is { StaticKeyword.RawKind: 0, Alias: null }
                ? dentro.Where(s => s is INamespaceSymbol) : dentro;
        }

        if (simbolo is INamedTypeSymbol tipo)
        {
            var estaticos = modelo.LookupStaticMembers(posicion, tipo);
            return tipo.TypeKind == TypeKind.Enum ? estaticos.Where(s => s is IFieldSymbol) : estaticos;
        }

        var tipoExpr = modelo.GetTypeInfo(izquierda).Type;
        if (tipoExpr is null or IErrorTypeSymbol) return [];
        if (tipoExpr is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } anulable
            && izquierda.Parent is MemberBindingExpressionSyntax or ConditionalAccessExpressionSyntax)
            tipoExpr = anulable.TypeArguments[0]; // «n?.» se comporta como el valor de dentro
        return modelo.LookupSymbols(posicion, tipoExpr, includeReducedExtensionMethods: true)
            .Where(s => !s.IsStatic || s is IMethodSymbol { MethodKind: MethodKind.ReducedExtension });
    }

    static bool Visible(ISymbol s) =>
        s.CanBeReferencedByName && !s.IsImplicitlyDeclared
        && s is not IMethodSymbol { MethodKind: MethodKind.Constructor or MethodKind.StaticConstructor or MethodKind.Destructor
                                    or MethodKind.UserDefinedOperator or MethodKind.Conversion or MethodKind.PropertyGet
                                    or MethodKind.PropertySet or MethodKind.EventAdd or MethodKind.EventRemove }
        && !s.GetAttributes().Any(a => a.AttributeClass?.Name switch
        {
            "ObsoleteAttribute" => true,
            // [EditorBrowsable(EditorBrowsableState.Never)]: oculto también en Visual Studio.
            "EditorBrowsableAttribute" => a.ConstructorArguments.FirstOrDefault().Value is 1,
            _ => false,
        });

    /// <summary>El tipo de sugerencia, con los nombres de iconos de CodeMirror.</summary>
    static string Clase(ISymbol s) => s switch
    {
        INamespaceSymbol => "namespace",
        INamedTypeSymbol { TypeKind: TypeKind.Interface } => "interface",
        INamedTypeSymbol { TypeKind: TypeKind.Enum } => "enum",
        INamedTypeSymbol => "class",
        ITypeParameterSymbol => "type",
        IMethodSymbol { MethodKind: MethodKind.LocalFunction } => "function",
        IMethodSymbol => "method",
        IPropertySymbol or IEventSymbol => "property",
        IFieldSymbol { IsConst: true } or IFieldSymbol { ContainingType.TypeKind: TypeKind.Enum } => "constant",
        IFieldSymbol => "property",
        _ => "variable", // locales, parámetros, variables de rango
    };

    static string? Detalle(ISymbol s, SemanticModel modelo, int posicion) => s switch
    {
        INamespaceSymbol => "espacio de nombres",
        INamedTypeSymbol t => t.TypeKind switch
        {
            TypeKind.Interface => "interfaz",
            TypeKind.Enum => "enum",
            TypeKind.Struct => t.IsRecord ? "record struct" : "struct",
            TypeKind.Delegate => "delegado",
            _ => t.IsRecord ? "record" : "clase",
        },
        ILocalSymbol l => l.Type.ToMinimalDisplayString(modelo, posicion),
        IParameterSymbol p => p.Type.ToMinimalDisplayString(modelo, posicion),
        IRangeVariableSymbol => null,
        IFieldSymbol { ContainingType.TypeKind: TypeKind.Enum, HasConstantValue: true } f => $"= {f.ConstantValue}",
        _ => s.ToDisplayString(FormatoDetalle),
    };
}

/// <summary>n: nombre · t: tipo de sugerencia · d: detalle (firma) · s: sobrecargas además de la primera</summary>
public record Elemento(
    [property: JsonPropertyName("n")] string Nombre,
    [property: JsonPropertyName("t")] string Tipo,
    [property: JsonPropertyName("d")] string? Detalle,
    [property: JsonPropertyName("s")] int Sobrecargas);

public class ResultadoCompletar
{
    /// <summary>Si son miembros de «expr.» (no se filtraron por la letra inicial).</summary>
    public bool Miembros { get; set; }
    public List<Elemento> Elementos { get; set; } = new();
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault)]
[JsonSerializable(typeof(ResultadoCompletar))]
partial class ContextoCompletar : JsonSerializerContext { }
