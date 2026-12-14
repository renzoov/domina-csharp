import type { GuiaDescarga } from '../tipos';

export default {
  intro: '<code>async void</code> es una trampa: nadie puede esperar al método y, si lanza una excepción, no hay quien la atrape y el proceso se cae. Vas a escribir una regla para el compilador, <b>DCS001</b>, que lo <b>subraya en el editor</b> como un aviso más, y un <b>arreglo</b> que lo cambia a <code>async Task</code> con un clic. Es la misma maquinaria que usan las reglas de Microsoft.',
  ejemplo: `$ dotnet build ejemplo
ejemplo/Program.cs(10,7): warning DCS001: 'Guardar' es async void: nadie puede esperarlo ni atrapar sus excepciones. Usa async Task.
ejemplo/Program.cs(27,18): warning DCS001: 'Cargar' es async void: nadie puede esperarlo ni atrapar sus excepciones. Usa async Task.
ejemplo/Program.cs(34,24): warning DCS001: Esta lambda async se convierte en un delegado que devuelve void: nadie puede esperarla ni atrapar sus excepciones`,
  requisitos: ['un editor que cargue analizadores (Visual Studio, VS Code con C# Dev Kit o Rider)'],
  aprender: ['árboles de sintaxis', 'el modelo semántico', 'DiagnosticAnalyzer', 'CodeFixProvider', 'trivia', 'símbolos y tipos'],
  comandos: [
    { comando: 'dotnet build ejemplo', para: 'Ver tu regla en un proyecto de verdad' },
    { comando: 'dotnet test --filter EventosTests', para: 'Correr solo las pruebas de una tarea' },
  ],
  tareas: [
    {
      titulo: 'Encontrar los async void',
      archivo: 'src/Analizadores/AsyncVoidAnalizador.cs',
      pruebas: 'MetodosTests',
      consigna: 'En <code>Initialize</code>, pide que el compilador te muestre cada <code>MethodDeclaration</code>. Si tiene <code>async</code> y devuelve <code>void</code>, reporta <code>Regla</code> <b>sobre el <code>void</code></b> (eso es lo que queda subrayado), con el nombre del método en el mensaje.',
      pistas: [
        '<code>context.RegisterSyntaxNodeAction(Analizar, SyntaxKind.MethodDeclaration);</code> y en <code>Analizar(SyntaxNodeAnalysisContext ctx)</code>, <code>var m = (MethodDeclarationSyntax)ctx.Node;</code>.',
        '<code>m.Modifiers.Any(SyntaxKind.AsyncKeyword)</code>; <code>m.ReturnType is PredefinedTypeSyntax p &amp;&amp; p.Keyword.IsKind(SyntaxKind.VoidKeyword)</code>. Reporta con <code>ctx.ReportDiagnostic(Diagnostic.Create(Regla, m.ReturnType.GetLocation(), m.Identifier.ValueText));</code>.',
      ],
    },
    {
      titulo: 'Los manejadores de eventos sí',
      archivo: 'src/Analizadores/AsyncVoidAnalizador.cs',
      pruebas: 'EventosTests',
      consigna: 'Un manejador de eventos <b>tiene</b> que devolver <code>void</code>: ahí <code>async void</code> está bien. Completa <code>EsManejadorDeEventos</code>: dos parámetros, el primero <code>object</code> y el segundo <code>EventArgs</code> <b>o una clase que herede de él</b>. Eso no se ve en la sintaxis: hace falta el modelo semántico.',
      pistas: [
        '<code>ctx.SemanticModel.GetDeclaredSymbol(ctx.Node)</code> te da el <code>IMethodSymbol</code>: el método como lo entiende el compilador, con los tipos ya resueltos.',
        'Busca <code>EventArgs</code> con <code>compilacion.GetTypeByMetadataName("System.EventArgs")</code> y sube por <code>tipo.BaseType</code> comparando con <code>SymbolEqualityComparer.Default.Equals</code>. Los símbolos no se comparan con <code>==</code>.',
      ],
    },
    {
      titulo: 'Funciones locales y lambdas',
      archivo: 'src/Analizadores/AsyncVoidAnalizador.cs',
      pruebas: 'LocalesTests',
      consigna: 'El mismo problema aparece en una función local <code>async void</code>, y en una lambda <code>async</code> que se convierte en un <code>Action</code>. Avísalas también. Una lambda no dice qué devuelve: lo decide el delegado al que se convierte, así que otra vez hace falta el modelo semántico.',
      pistas: [
        'Agrega <code>SyntaxKind.LocalFunctionStatement</code> a la acción de los métodos: tiene <code>Modifiers</code>, <code>ReturnType</code> e <code>Identifier</code> igual que un método.',
        'Para las lambdas, otra acción con <code>ParenthesizedLambdaExpression</code> y <code>SimpleLambdaExpression</code>. <code>ctx.SemanticModel.GetSymbolInfo(lambda).Symbol is IMethodSymbol { ReturnsVoid: true }</code> te dice si terminó siendo void. Reporta <code>ReglaLambda</code> sobre toda la lambda.',
      ],
    },
    {
      titulo: 'El arreglo',
      archivo: 'src/Analizadores/AsyncVoidArreglo.cs',
      pruebas: 'ArregloTests',
      consigna: 'Cuando el editor pide arreglos para DCS001, ofrece <b>Cambiar a async Task</b>: busca el nodo marcado y cámbialo por <code>Task</code>. Los árboles de Roslyn no se modifican: se crea uno nuevo con el cambio y un documento nuevo con ese árbol.',
      pistas: [
        '<code>var raiz = await context.Document.GetSyntaxRootAsync();</code> y <code>raiz.FindNode(context.Span, getInnermostNodeForTie: true)</code> te da el <code>void</code> que marcaste en la tarea 1.',
        '<code>context.RegisterCodeFix(CodeAction.Create(Titulo, ct =&gt; …, equivalenceKey: Titulo), context.Diagnostics);</code>. Adentro, <code>raiz.ReplaceNode(tipoVoid, SyntaxFactory.IdentifierName("Task"))</code> y <code>documento.WithSyntaxRoot(nueva)</code>.',
      ],
    },
    {
      titulo: 'Un arreglo prolijo',
      archivo: 'src/Analizadores/AsyncVoidArreglo.cs',
      pruebas: 'ProlijoTests',
      consigna: 'Un arreglo no puede romper el archivo: tiene que <b>conservar los comentarios y espacios</b> que rodeaban al <code>void</code>, agregar <code>using System.Threading.Tasks;</code> solo si falta, y no ofrecerse para las lambdas, donde cambiar el tipo no alcanza. Al terminar, <code>dotnet build ejemplo</code> y abre <code>ejemplo/Program.cs</code> en tu editor.',
      pistas: [
        'Los espacios y comentarios son <b>trivia</b>, y van pegados a los tokens. <code>.WithTriviaFrom(tipoVoid)</code> le pasa al <code>Task</code> nuevo la del <code>void</code> viejo.',
        'La raíz es un <code>CompilationUnitSyntax</code> con sus <code>Usings</code>. Un nodo hecho con <code>SyntaxFactory</code> no tiene espacios: <code>.NormalizeWhitespace()</code> se los pone. Para las lambdas, si el nodo marcado no es un <code>PredefinedTypeSyntax</code>, no registres nada.',
      ],
    },
  ],
} satisfies GuiaDescarga;
