// Temario (docs/temario.md). Tres líneas; cada una se divide en secciones y cada sección en lecciones.
// Cada lección tiene su página en /<linea>/<seccion>/<leccion>; el reto que cierra la sección, en
// /<linea>/<seccion>/reto.
//
// Los títulos pueden llevar `código` entre comillas invertidas: se muestran como código (tituloHtml).

export interface Leccion { slug: string; titulo: string }
export interface Seccion { n: number; slug: string; titulo: string; lecciones: Leccion[]; insignia?: string }
export interface Linea {
  slug: 'lenguaje' | 'por-dentro' | 'historia';
  n: number;
  titulo: string;
  /** Color de la línea (variable CSS): el selector, el menú y su temario se tiñen de él */
  color: string;
  /** Color del menú lateral, si no es el de la línea */
  colorMenu?: string;
  /** Frase corta para la bienvenida */
  lema: string;
  /** Qué recorre la línea, para la cabecera de su temario */
  texto: string;
  secciones: Seccion[];
}

export const SLUG_RETO = 'reto';
export const TITULO_RETO = 'Reto de la sección';

/** Convierte un título en slug: minúsculas, sin tildes ni signos, con guiones */
export function aSlug(texto: string): string {
  return texto
    .replace(/C#/g, 'csharp').replace(/\.NET/g, 'net')
    .normalize('NFD').replace(/[̀-ͯ]/g, '')
    .toLowerCase().replace(/ñ/g, 'n')
    .replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '');
}

/** Título con `código` en HTML (para el menú, el temario y la página) */
export const tituloHtml = (t: string) =>
  t.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/`([^`]+)`/g, '<code>$1</code>');
/** Título en texto plano (para <title>, buscadores y atributos) */
export const tituloPlano = (t: string) => t.replace(/`/g, '');

/**
 * Una sección a partir de su título y sus lecciones, separadas por « · ».
 * Cada lección puede fijar su slug con «slug|Título»; si no, se saca del título.
 */
function seccion(n: number, slug: string, titulo: string, lecciones: string, insignia?: string): Seccion {
  return {
    n, slug, titulo, insignia,
    lecciones: lecciones.split(' · ').map((x) => {
      const [s, t] = x.includes('|') ? x.split('|') : [aSlug(x), x];
      return { slug: s, titulo: t };
    }),
  };
}

export const LINEAS: Linea[] = [
  {
    slug: 'lenguaje', n: 1, titulo: 'El lenguaje', color: 'var(--l1)', colorMenu: 'var(--l2)', lema: 'De cero a C# 15',
    texto: 'C# de principio a fin: variables, métodos, clases, genéricos, LINQ, asincronía y lo nuevo de C# 15, con ejemplos que puedes editar y ejecutar aquí mismo.',
    secciones: [
      seccion(0, 'antes-de-empezar', 'Antes de empezar', 'que-es-csharp-y-que-es-net|Qué es C# y qué es .NET · instalar-el-sdk|Instalar el SDK y elegir editor · tu-primer-programa|Tu primer programa con `dotnet run app.cs` · proyectos-y-la-cli|Proyectos, soluciones y la CLI `dotnet` · leer-un-error|Cómo leer un error del compilador · depurar|Depurar: pausar el programa y mirar adentro'),
      seccion(1, 'fundamentos', 'Fundamentos', 'variables-y-tipos|Variables y tipos · numeros|Números enteros, de coma flotante y `decimal` · desbordamiento|Desbordamiento y `checked` · texto|Texto: `string`, `char`, interpolación y raw strings · booleanos-y-operadores|Booleanos y operadores · conversiones|Conversiones, `Parse` y `TryParse` · var-y-const|`var` y `const` · entrada-y-salida|Entrada y salida por consola'),
      seccion(2, 'control-de-flujo', 'Control de flujo', 'if-y-ternario|`if` y el operador ternario · switch|`switch`: instrucción y expresión · bucles|Bucles `while`, `do`, `for` y `foreach` · break-y-continue|`break` y `continue`, también con etiqueta · bloques-y-ambito|Bloques, ámbito y declaraciones · preprocesador|Directivas del preprocesador'),
      seccion(3, 'metodos', 'Métodos', 'declarar-y-llamar|Declarar y llamar métodos · parametros|Parámetros: por valor, `ref`, `out` e `in` · opcionales-y-params|Opcionales, con nombre y `params` · sobrecarga|Sobrecarga · funciones-locales-y-recursion|Funciones locales y recursión · tuplas|Tuplas y deconstrucción'),
      seccion(4, 'colecciones', 'Colecciones', 'Arrays · `Index` y `Range` · `List<T>` · `Dictionary`, `HashSet`, `Queue` y `Stack` · Collection expressions · Colecciones inmutables y frozen'),
      seccion(5, 'errores-y-excepciones', 'Errores y excepciones', '`try`, `catch` y `finally` · Lanzar excepciones · Filtros `when` · Excepciones propias · Excepciones o resultados'),
      seccion(6, 'clases-y-objetos', 'Clases y objetos', 'Clases y objetos · Campos, propiedades y `field` · Constructores, `init` y `required` · Miembros y clases `static` · Modificadores de acceso · espacios-de-nombres|Espacios de nombres, `using` y `file` · Clases y miembros parciales · Indexadores y clases anidadas'),
      seccion(7, 'herencia-e-interfaces', 'Herencia, interfaces y polimorfismo', 'Herencia y `base` · `virtual`, `override` y `new` · Clases abstractas y selladas · Lo que heredas de `object` · Interfaces · Miembros por defecto en interfaces · Jerarquías cerradas `closed`'),
      seccion(8, 'valor-y-referencia', 'Valor y referencia', 'Qué se copia al asignar · Structs · Records · Enums y banderas · Boxing y unboxing · Igualdad · operadores-y-conversiones|Operadores y conversiones propios · `null` y sus operadores · Referencias anulables'),
      seccion(9, 'pattern-matching', 'Pattern matching', '`is` y patrones de tipo · Patrones de propiedad y posicionales · Patrones relacionales y lógicos · Patrones de lista · `switch` exhaustivo'),
      seccion(10, 'uniones', 'Uniones', 'Antes de las uniones · Declarar una `union` · `switch` exhaustivo sobre uniones · Uniones genéricas: `Resultado` y `Opcion` · Uniones propias sin boxing · Uniones, `closed` y enums', 'C# 15'),
      seccion(11, 'genericos', 'Genéricos', 'Por qué existen los genéricos · Clases y métodos genéricos · Restricciones · Covarianza y contravarianza · Generic math'),
      seccion(12, 'delegados-lambdas-y-eventos', 'Delegados, lambdas y eventos', 'Delegados · `Func`, `Action` y `Predicate` · Lambdas · Closures · Eventos · Lambdas modernas · Expression trees'),
      seccion(13, 'extensiones', 'Extensiones', 'Métodos de extensión · Bloques `extension` · Indexadores de extensión'),
      seccion(14, 'iteradores-y-linq', 'Iteradores y LINQ', '`foreach` por dentro · `yield return` · Filtrar, proyectar y ordenar · Agrupar, unir y agregar · Ejecución diferida e inmediata · Sintaxis de consulta y de métodos · `IEnumerable` contra `IQueryable`'),
      seccion(15, 'texto-fechas-y-datos', 'Texto, fechas y datos', 'Strings inmutables e interning · `StringBuilder` y formato · Cultura y globalización · Expresiones regulares · Fechas y horas · JSON con `System.Text.Json` · Archivos y streams'),
      seccion(16, 'recursos', 'Recursos', '`IDisposable` y `using` · El patrón Dispose · Finalizadores y `SafeHandle` · `IAsyncDisposable`'),
      seccion(17, 'estilo-funcional', 'Estilo funcional', 'Inmutabilidad · Funciones de orden superior · Currificación y memoización · Recursión sin desbordar la pila · `Resultado` y `Opcion` con uniones'),
      seccion(18, 'asincronia', 'Asincronía', 'Síncrono, asíncrono, concurrente y paralelo · `Task` y `Task<T>` · `async` y `await` · La máquina de estados · Runtime Async · Contexto de sincronización · Cancelación y timeouts · `WhenAll`, `WhenAny` y `WhenEach` · `ValueTask` · `IAsyncEnumerable` · `TaskCompletionSource`'),
      seccion(19, 'concurrencia-y-paralelismo', 'Concurrencia y paralelismo', 'Hilos y el thread pool · Condiciones de carrera · `lock` y el tipo `Lock` · `Interlocked`, `Monitor` y `SemaphoreSlim` · Colecciones concurrentes · `Parallel` · PLINQ · Channels · Deadlocks y otras trampas'),
      seccion(20, 'alto-rendimiento', 'Alto rendimiento', '`Span<T>` · `Memory<T>` · ref-returns-y-ref-locals|`ref` returns y `ref` locals · `ref struct` y `scoped` · `stackalloc` y `ArrayPool` · `unsafe` y punteros · SIMD · Medir con BenchmarkDotNet · P/Invoke'),
      seccion(21, 'metaprogramacion', 'Metaprogramación', 'Reflexión · Atributos · `dynamic` · Generadores de código · Analizadores'),
      seccion(22, 'escribir-buen-csharp', 'Escribir buen C#', 'Convenciones y estilo · Analizadores y `.editorconfig` · Pruebas con xUnit · Buenas prácticas'),
    ],
  },
  {
    slug: 'por-dentro', n: 2, titulo: 'Por dentro', color: 'var(--l2)', lema: 'Lo que no se ve',
    texto: 'Qué pasa entre tu archivo .cs y la CPU: Roslyn, el ensamblado y su IL, el CLR, el JIT y el recolector de basura.',
    secciones: [
      seccion(23, 'el-viaje-completo', 'El viaje completo', 'de-program-cs-a-la-cpu|De `Program.cs` a la CPU · cpu-memoria-y-sistema-operativo|CPU, memoria y sistema operativo · compilado-interpretado-y-maquina-virtual|Compilado, interpretado y máquina virtual'),
      seccion(24, 'roslyn', 'Roslyn, el compilador', 'Qué es Roslyn · Léxico: de texto a tokens · El árbol de sintaxis · Semántica: símbolos y tipos · Lowering · Emitir IL y metadatos'),
      seccion(25, 'el-ensamblado', 'El ensamblado', 'Qué hay dentro de un `.dll` · El `.exe` y el `.dll`: el apphost · IL: una máquina de pila · Leer IL de verdad · `runtimeconfig.json`, `deps.json` y NuGet'),
      seccion(26, 'el-clr', 'El CLR', 'CLI, CTS, CLS y ECMA-335 · El arranque · Cargar ensamblados · Un objeto en memoria · Cómo se llama a un método · Cómo se implementan los genéricos · Las excepciones por dentro'),
      seccion(27, 'jit-y-aot', 'JIT y AOT', 'Qué es el JIT · Tiered compilation y PGO · Optimizaciones del JIT · Ver el ensamblador · ReadyToRun · Native AOT y trimming · Mono y WebAssembly'),
      seccion(28, 'memoria-y-gc', 'Memoria y recolector de basura', 'pila-y-heap|Pila y heap · asignar-un-objeto|Cómo se asigna un objeto · generaciones|Generaciones, LOH y POH · marcar-y-compactar|Marcar, barrer y compactar · modos-del-gc|Workstation, Server y DATAS · finalizacion-y-referencias-debiles|Finalización y referencias débiles · fugas-de-memoria|Fugas de memoria'),
    ],
  },
  {
    slug: 'historia', n: 3, titulo: 'Historia de .NET', color: 'var(--l3)', lema: 'De 2002 a hoy',
    texto: 'Cómo llegamos aquí: de .NET Framework 1.0 a .NET 11, de Windows a todas partes y de C# 1 a C# 15.',
    secciones: [
      seccion(29, 'la-evolucion-de-net', 'La evolución de .NET', 'antes-de-net|Antes de .NET · net-framework|.NET Framework: de 1.0 a 4.8 · mono-xamarin-y-unity|Mono, Xamarin y Unity · net-core|.NET Core: abierto y multiplataforma · un-solo-net|Un solo .NET: de .NET 5 a .NET 11 · csharp-version-por-version|C# versión por versión'),
    ],
  },
];

export interface Parada { ruta: string; titulo: string; seccion: Seccion; reto: boolean }

/** Todas las paradas de una línea en orden: lecciones de cada sección y su reto */
export function recorrido(l: Linea): Parada[] {
  return l.secciones.flatMap((s) => [
    ...s.lecciones.map((x) => ({ ruta: ruta(l.slug, s.slug, x.slug), titulo: x.titulo, seccion: s, reto: false })),
    { ruta: ruta(l.slug, s.slug, SLUG_RETO), titulo: TITULO_RETO, seccion: s, reto: true },
  ]);
}

export const ruta = (linea: string, seccion: string, leccion?: string) => `/${linea}/${seccion}${leccion ? `/${leccion}` : ''}`;
export const totalLecciones = (l: Linea) => l.secciones.reduce((n, s) => n + s.lecciones.length, 0);
export const lineaDe = (slug: string | undefined) => LINEAS.find((l) => l.slug === slug);
export const totalSecciones = LINEAS.reduce((n, l) => n + l.secciones.length, 0);
export const totalTodas = LINEAS.reduce((n, l) => n + totalLecciones(l), 0);
