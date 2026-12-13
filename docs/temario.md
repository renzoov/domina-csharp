# domina-csharp: propuesta de temario (borrador v1)

Propuesta del 2026-12-12, para discutir con grill-me. Nada está decidido todavía.

El curso tiene **dos ejes**: el lenguaje a fondo (de cero a C# 15) y **qué pasa por dentro** (Roslyn, ensamblados, IL, CLR, JIT, GC). Los frameworks de aplicaciones (ASP.NET Core, Blazor, MAUI…) **no se enseñan**: solo aparecen en un mapa final que dice para qué sirve cada uno.

Todo el código de las lecciones se compila y se ejecuta en el navegador con Roslyn y el runtime de .NET 11 en WebAssembly (ver `/prueba-compilador`). Ya se comprobó que el motor compila uniones de C# 15 y `continue` con etiqueta.

## Libros usados como guía (solo orden y cobertura: no se copia nada)

### Los que pediste

| Libro | Año / versión | Para qué sirve aquí |
|---|---|---|
| Price, *C# 14 and .NET 10*, 10.ª ed. (Packt) | 2025 · C# 14 | Columna vertebral del orden para principiantes: sintaxis, flujo, funciones, POO, interfaces, genéricos, empaquetado, Native AOT y apps de un solo archivo (`dotnet run app.cs`). Su mitad final (EF Core, ASP.NET Core, Blazor) queda fuera, salvo para el mapa |
| Wagner, *Effective C#*, 3.ª ed. (Addison-Wesley) | 2017 · C# 7 | 50 buenas prácticas: `readonly` contra `const`, boxing, el patrón Dispose, restricciones genéricas, varianza, LINQ diferido y filtros de excepción. Se convierten en notas del tipo «haz esto, no aquello» dentro de cada lección |
| Rahman, *C# Deconstructed* (Apress) | 2014 · .NET 4.5 | Justo la idea del eje 2: CPU, memoria, sistema operativo, máquina virtual, CLR, ensamblado PE, arranque del CLR, cargador de clases y JIT. Muy centrado en Windows y .NET Framework |
| Lidin, *.NET IL Assembler* (Apress) | 2013 · .NET 4.5 | IL y metadatos: estructura del ejecutable gestionado, tablas de metadatos, firmas, instrucciones IL y excepciones gestionadas. El IL casi no cambió: sigue vigente |
| Sarcar, *Delegates, Events, and Lambda Expressions* (Apress) | 2025 | Delegados, multicast, `Func`/`Action`, métodos anónimos, eventos estándar y lambdas |
| Freeman, *Pro .NET 4 Parallel Programming* (Apress) | 2010 · .NET 4 | Tareas, datos compartidos, coordinación, `Parallel`, PLINQ y algoritmos paralelos. La API sigue igual, pero no tiene `async`/`await` |
| Kokosa, *Pro .NET Memory Management*, 1.ª ed. (Apress) | 2018 | Lo más completo sobre memoria y GC: asignación, generaciones, mark, plan, sweep y compact, modos de GC, finalización, `Span<T>` y `unsafe` |
| Sarcar, *Task Programming in C# and .NET* (Apress) | 2025 | Tareas, continuaciones, excepciones, cancelación, progreso y `TaskCompletionSource` |
| Mukherjee, *Thinking in LINQ* (Apress) | 2014 | Recetas de LINQ aplicadas a problemas reales. Sirve como fuente de **ejercicios**, no de orden |
| Dobovizki, *C# Concurrency* (Manning) | 2025 | El mejor para explicar `async`/`await` por dentro: «el compilador reescribe tu código», hilos, trampas clásicas, cancelación, contexto de sincronización, colecciones thread-safe y `IAsyncEnumerable` |
| McLean Hall, *Adaptive Code via C#* (Microsoft) | 2014 | SOLID, capas, inyección de dependencias y pruebas. Solo para una sección corta de diseño |
| Richter, *CLR via C#*, 4.ª ed. (Microsoft) | 2012 · .NET 4.5 | La referencia clásica del eje 2: modelo de ejecución, ensamblados, tipos por valor y por referencia, métodos, genéricos, delegados, excepciones, GC y threading. Hay partes obsoletas: AppDomains, CAS, ensamblados con nombre seguro en el GAC y WinRT |
| Cleary, *Concurrency in C# Cookbook*, 2.ª ed. (O'Reilly) | 2019 · C# 8 | Async, streams asíncronos, paralelismo, Dataflow, Rx, cancelación, sincronización y planificación. Recetas útiles para ejercicios |
| Simon J. Painter, *Functional Programming with C#* (O'Reilly) | 2023 · C# 11 | Funciones de orden superior, **uniones discriminadas hechas a mano** (el antecedente directo de `union` en C# 15), Maybe/Result, currificación, recursión y memoización |

### Adicionales que analicé (de la misma carpeta)

| Libro | Por qué lo sumé |
|---|---|
| Michaelis, *Essential C# 12.0* (Addison-Wesley, 2024) | El orden más limpio del lenguaje completo: tipos, operadores, métodos, clases, herencia, interfaces, structs y records, genéricos, delegados, LINQ, iteradores, reflexión, async, paralelismo, interop y **la CLI por dentro** (CIL, CTS, CLS, metadatos y AOT) |
| Albahari, *C# 12 in a Nutshell* (O'Reilly, 2024) | Referencia para no dejar huecos en el lenguaje y en la BCL esencial |
| Skeet, *C# in Depth*, 4.ª ed. (Manning, 2019) | El lenguaje **versión por versión** (C# 2 a 8) y cómo se implementa `async`. Es la base de la sección de historia |
| Kokosa, Gosse y otros, *Pro .NET Memory Management*, 2.ª ed. (Apress, 2024) | Versión actualizada del libro de memoria: GC por regiones y ajustes nuevos |
| Duszyński, *.NET 10 Revealed* (Apress, 2025) | Novedades de C# 14 y .NET 10, sobre todo el JIT (devirtualización, escape analysis y arrays en la pila) |
| Love, *The C# Type System* (No Starch, 2023) | Valor contra referencia, copias implícitas y defensivas, igualdad y polimorfismo con structs |
| Bock, *.NET Development Using the Compiler API* (Apress, 2016) | Roslyn como librería: árboles de sintaxis, analizadores, code fixes y scripting |
| Ingebrigtsen, *Metaprogramming in C#* (Packt, 2023) | Reflexión, atributos, expresiones, DLR, **generadores de código** y análisis estático con Roslyn |
| Goldshtein, *Pro .NET Performance* (Apress, 2012) | Tipos por dentro (encabezado del objeto, MethodTable), medición y patrones de rendimiento |
| McNamara, *Ultimate C# for High-Performance Applications* (Orange, 2025) | Paralelismo, sincronización y thread pool, con ejemplos actuales |

## Lo que los libros no tienen o tienen desfasado (se escribe desde investigación propia)

El libro más nuevo llega a **C# 14 / .NET 10**. Todo lo de **C# 15 / .NET 11** (GA el 10 de noviembre de 2026, versión STS) sale de la documentación oficial, y se probó con el SDK 11.0.101 instalado:

- **Uniones (`union`)**: `public union Mascota(Gato, Perro, Ave);`, conversiones implícitas desde cada caso, `switch` exhaustivo sin `_`, uniones genéricas y con cuerpo, uniones propias con `[Union]` (con el patrón sin boxing `HasValue`/`TryGetValue`) y soporte en `System.Text.Json`.
- **Jerarquías cerradas (`closed`)**: solo se puede heredar dentro del mismo ensamblado, y el `switch` queda exhaustivo.
- **Argumentos en collection expressions**: `[with(capacity: 10), .. valores]`.
- **Indexadores de extensión**, en bloques `extension`. Si el tipo ya tiene un indexador propio (como `string`), ese tiene prioridad.
- **`break` y `continue` con etiqueta**.
- **Miembros estáticos no virtuales en interfaces** sobre runtimes antiguos.
- **Seguridad de memoria (preview)**: punteros sin `unsafe` para declarar, `unsafe(expr)` y `safe` en `extern`.
- **.NET 11, runtime**: **Runtime Async** (el runtime suspende y reanuda los métodos `async` en lugar de la máquina de estados del compilador, con trazas de 13 a 5 frames), JIT (bounds checks, devirtualización de genéricos virtuales, plegado de `switch` y de `SequenceEqual`), base x86-64-v2, FP16 por hardware, nuevas APIs SIMD, `Decimal32/64/128`, Zstandard, `dotnet run -e` y `#:include` en apps de archivo.

También falta en los libros clásicos (CLR via C#, C# Deconstructed, IL Assembler y Parallel Programming), que son de la era .NET Framework:

- **El host moderno**: `dotnet` → `hostfxr` → `hostpolicy` → `coreclr`, el *apphost* (por qué hay un `.exe` y un `.dll`), `runtimeconfig.json` y `deps.json`, y `AssemblyLoadContext` en lugar de AppDomains.
- **JIT moderno**: tiered compilation (.NET Core 3.0), OSR (.NET 7), PGO dinámico por defecto (.NET 8), ReadyToRun, Native AOT y trimming.
- **GC moderno**: regiones (.NET 7), DATAS (por defecto con Server GC desde .NET 9) y Pinned Object Heap.
- **El lenguaje de C# 8 a C# 14** que los libros viejos no tienen: referencias anulables, switch expressions, patrones (incluidos los de lista), records, `init`, `required`, top-level statements, raw strings, generic math, constructores primarios, collection expressions, `params` de colecciones, el tipo `Lock`, `field`, miembros de extensión, `?.=`, `allows ref struct` y conversiones de `Span`.
- **LINQ nuevo**: `CountBy`, `AggregateBy` e `Index` (.NET 9), `LeftJoin` y `RightJoin` (.NET 10), y `Task.WhenEach` (.NET 9).

---

## Línea 1 · El lenguaje

Cada lección trae varios ejemplos ejecutables y la insignia de versión (C# 8 a C# 15) en las novedades.

| # | Sección | Lecciones |
|---|---|---|
| 0 | **Antes de empezar** | Qué es C# y qué es .NET (SDK, runtime y librerías) · Instalar el SDK y elegir editor · Tu primer programa con `dotnet run app.cs` · Proyectos, soluciones y la CLI `dotnet` · Cómo leer un error del compilador |
| 1 | **Fundamentos** | Variables y tipos · Números enteros, de coma flotante y `decimal` · Desbordamiento y `checked` · Texto: `string`, `char`, interpolación, raw strings y UTF-8 · Booleanos y operadores · Conversiones y `Parse`/`TryParse` · `var`, `const` y `readonly` · Entrada y salida por consola |
| 2 | **Control de flujo** | `if` y el operador ternario · `switch`: instrucción y expresión · Bucles `while`, `do`, `for` y `foreach` · `break` y `continue` con etiqueta (C# 15) · Bloques, ámbito y declaraciones · Directivas del preprocesador |
| 3 | **Métodos** | Declarar y llamar métodos · Parámetros por valor, `ref`, `out`, `in` y `ref readonly` · Opcionales, con nombre y `params` (C# 13) · Sobrecarga · Funciones locales y recursión · Tuplas y deconstrucción |
| 4 | **Colecciones** | Arrays (simples, multidimensionales y escalonados) · `Index` y `Range` · `List<T>` · `Dictionary`, `HashSet`, `Queue` y `Stack` · Collection expressions y sus argumentos `with(...)` (C# 12 y 15) · Colecciones inmutables y frozen |
| 5 | **Errores y excepciones** | `try`, `catch` y `finally` · Lanzar excepciones y `throw` como expresión · Filtros `when` · Excepciones propias · Excepciones o resultados: el patrón `Try` |
| 6 | **Clases y objetos** | Clases y objetos · Campos, propiedades y `field` (C# 14) · Constructores, constructores primarios, `init` y `required` · Miembros y clases `static` · Modificadores de acceso y encapsulación · Clases y miembros parciales · Indexadores y clases anidadas |
| 7 | **Herencia, interfaces y polimorfismo** | Herencia y `base` · `virtual`, `override` y `new` · Clases abstractas y selladas · Lo que heredas de `object` · Interfaces · Miembros por defecto y estáticos en interfaces · Jerarquías cerradas `closed` (C# 15) |
| 8 | **Valor y referencia** | Qué se copia al asignar · Structs, `readonly struct` y `record struct` · Records y la igualdad por valor · Enums y banderas · Boxing y unboxing · Igualdad: `==`, `Equals` e `IEquatable<T>` · `null`: `Nullable<T>`, `?.`, `??`, `??=` y `?.=` (C# 14) · Referencias anulables |
| 9 | **Pattern matching** | `is` y patrones de tipo · Patrones de propiedad y posicionales · Patrones relacionales y lógicos · Patrones de lista · `switch` exhaustivo |
| 10 | **Uniones** (C# 15) | Antes de las uniones: jerarquías, `OneOf` y los errores de siempre · Declarar una `union` · `switch` exhaustivo sobre uniones · Uniones genéricas y con cuerpo: `Resultado<T>` y `Opcion<T>` · Uniones propias con `[Union]`, sin boxing · Uniones, `closed` y enums: cuándo usar cada uno |
| 11 | **Genéricos** | Por qué existen los genéricos · Clases y métodos genéricos · Restricciones, incluida `allows ref struct` (C# 13) · Covarianza y contravarianza · Generic math: `INumber<T>` y `static abstract` |
| 12 | **Delegados, lambdas y eventos** | Delegados · `Func`, `Action` y `Predicate` · Lambdas · Closures: qué captura una lambda · Eventos y publicar/suscribir · Lambdas modernas: tipo natural y modificadores (C# 14) · Expression trees |
| 13 | **Extensiones** | Métodos de extensión · Bloques `extension`: propiedades, estáticos y operadores (C# 14) · Indexadores de extensión (C# 15) |
| 14 | **Iteradores y LINQ** | `foreach` por dentro: `IEnumerable` · `yield return` · Filtrar, proyectar y ordenar · Agrupar, unir y agregar (incluidos `CountBy` y `LeftJoin`) · Ejecución diferida e inmediata · Sintaxis de consulta y de métodos · `IEnumerable` contra `IQueryable` |
| 15 | **Texto, fechas y datos** | Strings inmutables e *interning* · `StringBuilder` y formato · Cultura y globalización · Expresiones regulares, también las generadas por el compilador · Fechas y horas: `DateTime`, `DateOnly` y `TimeProvider` · JSON con `System.Text.Json` · Archivos y streams |
| 16 | **Recursos** | `IDisposable` y `using` · El patrón Dispose · Finalizadores y `SafeHandle` · `IAsyncDisposable` |
| 17 | **Estilo funcional** | Inmutabilidad · Funciones de orden superior y composición · Currificación, aplicación parcial y memoización · Recursión sin desbordar la pila · `Resultado` y `Opcion` con uniones |
| 18 | **Asincronía** | Síncrono, asíncrono, concurrente y paralelo · `Task` y `Task<T>` · `async` y `await` · La máquina de estados que escribe el compilador · Runtime Async: lo nuevo de .NET 11 · Contexto de sincronización y `ConfigureAwait` · Cancelación y timeouts · Excepciones, `WhenAll`, `WhenAny` y `WhenEach` · `ValueTask` · `IAsyncEnumerable` y `await foreach` · `TaskCompletionSource` |
| 19 | **Concurrencia y paralelismo** | Hilos y el thread pool · Condiciones de carrera · `lock` y el tipo `Lock` (C# 13) · `Interlocked`, `Monitor` y `SemaphoreSlim` · Colecciones concurrentes · `Parallel.For`, `ForEach` y `ForEachAsync` · PLINQ · Channels: productor y consumidor · Deadlocks y otras trampas clásicas |
| 20 | **Alto rendimiento** | `Span<T>` y `ReadOnlySpan<T>` · `Memory<T>` · `ref struct`, `scoped` y campos `ref` · `stackalloc` y `ArrayPool` · `unsafe`, punteros y las reglas de seguridad de memoria (C# 15, preview) · SIMD con `Vector<T>` · Medir con BenchmarkDotNet · P/Invoke y `LibraryImport` |
| 21 | **Metaprogramación** | Reflexión · Atributos · `dynamic` y el DLR · Generadores de código · Analizadores y code fixes |
| 22 | **Escribir buen C#** | Convenciones y estilo · Analizadores y `.editorconfig` · Pruebas unitarias con xUnit · Buenas prácticas (de *Effective C#*). SOLID e inyección de dependencias: recuadro que enlaza a domina-patrones |

## Línea 2 · Por dentro

Es el corazón visual del sitio, con animaciones GSAP y visualizadores que usan **el compilador real** (por ejemplo, el árbol de sintaxis o el IL de **tu** código).

| # | Sección | Lecciones |
|---|---|---|
| 23 | **El viaje completo** | De `Program.cs` a la CPU: el mapa (una animación que se recorre paso a paso) · CPU, memoria y sistema operativo: lo mínimo que necesitas · Compilado, interpretado y máquina virtual: dónde cae C# |
| 24 | **Roslyn, el compilador** | Qué es Roslyn: un compilador que también es librería · Léxico: de texto a tokens · Sintaxis: el árbol de sintaxis (visualizador en vivo) · Semántica: símbolos, tipos y *binding* · *Lowering*: en qué convierte `foreach`, `using`, lambdas, records y `async` · Emitir: IL y metadatos |
| 25 | **El ensamblado** | Qué hay dentro de un `.dll`: PE, cabecera CLI, metadatos y manifiesto · Por qué tu app tiene un `.exe` y un `.dll`: el *apphost* · IL: una máquina de pila (visualizador de la pila de evaluación) · Leer IL de verdad: ILSpy y `ildasm` · `runtimeconfig.json`, `deps.json` y NuGet |
| 26 | **El CLR** | CLI, CTS, CLS y ECMA-335: las reglas del juego · El arranque: `dotnet` → `hostfxr` → `hostpolicy` → `coreclr` · Cargar ensamblados: `AssemblyLoadContext` · Un objeto en memoria: encabezado, MethodTable y campos · Cómo se llama a un método: estático, virtual (vtable) y de interfaz · Cómo se implementan los genéricos · Las excepciones por dentro |
| 27 | **JIT y AOT** | Qué es el JIT: del stub al código máquina · Tiered compilation, OSR y PGO dinámico · Optimizaciones: inlining, devirtualización, bounds checks y objetos en la pila · Ver el ensamblador que genera el JIT · ReadyToRun · Native AOT y trimming · Mono, intérpretes y WebAssembly (cómo funciona este sitio) |
| 28 | **Memoria y recolector de basura** | Pila y heap · Cómo se asigna un objeto · Generaciones, LOH y POH · Mark, plan, sweep y compact · Workstation, Server, Background y DATAS · Finalización y referencias débiles · Fugas de memoria y cómo encontrarlas (`dotnet-counters`, `dotnet-gcdump`) |

## Línea 3 · Historia de .NET

Una línea de tiempo interactiva con GSAP: ramas que nacen y se juntan, y C# en paralelo.

| # | Sección | Lecciones |
|---|---|---|
| 29 | **La evolución de .NET** | Antes de .NET: COM, Java y la apuesta de Microsoft · .NET Framework 1.0 a 4.8 (2002–2019) · Mono, Xamarin y Unity: .NET fuera de Windows · .NET Core: código abierto y multiplataforma (2014–2019) · Un solo .NET: de .NET 5 a .NET 11, y LTS contra STS · C# versión por versión: de C# 1 a C# 15 |

## Apartado final · ¿Qué puedo construir con C#?

Una página de mapa, con tarjetas por objetivo y una descripción corta de cada tecnología, más su enlace oficial. **No se enseñan.**

- **Web**: ASP.NET Core MVC, Razor Pages y Blazor.
- **Servicios y APIs**: Minimal API, la API REST clásica con controladores, gRPC y SignalR.
- **Escritorio**: WPF, Windows Forms, WinUI y Avalonia.
- **Móvil y multiplataforma**: .NET MAUI.
- **Juegos**: Unity y Godot.
- **Nube y servicios distribuidos**: .NET Aspire, Azure Functions y Worker Services.
- **Datos**: Entity Framework Core y Dapper.
- **IA**: Microsoft.Extensions.AI y Semantic Kernel.

## Números (borrador)

| | |
|---|---|
| Secciones | 30 (23 del lenguaje, 6 por dentro, 1 de historia) + el mapa |
| Lecciones | ≈ 190 |
| Animaciones GSAP previstas | el viaje completo, pila y heap, boxing, máquina de estados de `async`, Runtime Async antes y después, LINQ diferido, árbol de sintaxis, pila de evaluación del IL, stub → JIT, tiered compilation, generaciones del GC, mark/compact y la línea de tiempo de .NET |
