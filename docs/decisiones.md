# domina-csharp: decisiones

Acordadas el 2026-12-12 en una sesión de preguntas y respuestas (grill-me, una pregunta a la vez). El temario está en [`temario.md`](temario.md).

## Producto

- Curso de C# en español, de la serie domina-*. Dos ejes: **el lenguaje a fondo** (de cero a C# 15) y **qué pasa por dentro** (Roslyn, ensamblados, IL, CLR, JIT y GC). Más una sección de **historia de .NET**.
- **Público:** desde cero, con atajos opcionales del tipo «¿Ya programas? Salta a…» para quien viene de otro lenguaje.
- **Fuera de alcance:** ASP.NET Core MVC, Blazor, Minimal API y controladores, ADO.NET y EF Core. Irán en un sitio aparte, **domina-net**. Aquí solo aparece el mapa «¿Qué puedo construir con C#?», que enlaza a domina-net en Web, APIs y Datos.
- Los libros de `F:\MATERIAL DE ESTUDIO\LIBROS\Libros\BackEnd_Microsoft\C#` orientan el orden y la cobertura. **Nunca se copia su contenido.** Lo nuevo (C# 15 y .NET 11) se escribe desde la documentación oficial y se verifica con el SDK.

## Estructura

- **Línea 1 · El lenguaje** (secciones 0 a 22), **Línea 2 · Por dentro** (23 a 28) y **Línea 3 · Historia** (29), más el mapa final.
- «Por dentro» es una línea propia y completa. Las lecciones del lenguaje traen recuadros **«Bajo el capó»** que adelantan el tema y enlazan a ella, y la lección «El viaje completo» aparece temprano.
- La sección 22, «Escribir buen C#», queda reducida a convenciones, analizadores y `.editorconfig`, xUnit y las prácticas de *Effective C#*. **SOLID y la inyección de dependencias enlazan a domina-patrones.**

## Lecciones y ejercicios

- Varios ejemplos ejecutables por lección, con insignia de versión (C# 8 a C# 15) en las novedades.
- **Código en español** con las convenciones de .NET (PascalCase, prefijo `I` y sufijo `Async`). En el texto se traduce lo que tiene una traducción natural (recolector de basura, hilo) y se deja en inglés lo que nadie traduce (*boxing*, JIT, IL, *pattern matching*). La primera aparición de cada término enlaza al glosario con sus dos nombres.
- **Formatos de ejercicio:** Laboratorio (pruebas con el compilador real), Predice la salida, Ordena la salida, Detective (errores `CS####` reales y stack traces), Sé el CLR, Autoevaluación y un **Reto** al cerrar cada sección.
  - **Sé el CLR** (`SeElClr.astro`, 2026-12-13): el alumno hace de runtime. Se resalta una línea y elige qué hace el CLR; al acertar, los paneles (pila, heap, pila de llamadas, consola, pila de evaluación del IL…) cambian como la memoria real. Está en 7 lecciones: Boxing y unboxing, Pila y heap, Cómo se llama a un método, Las excepciones por dentro, Marcar y compactar, Qué es el JIT e IL: una máquina de pila.
  - **Autoevaluación** (`Autoevaluacion.astro`, 2026-12-13): 4 preguntas seguidas, una sola oportunidad por pregunta, puntaje al final y enlaces a las lecciones que conviene repasar. Va al principio del reto de cada una de las 30 secciones («Antes del reto: ¿cómo vas?»). Las preguntas sueltas de opción múltiple pasaron a llamarse «Elige la respuesta».

## Motor de C# en el navegador

- Roslyn y el runtime de .NET 11 en WebAssembly, dentro de un Web Worker (la prueba de concepto se hizo en `/prueba-compilador`, borrada el 2026-12-13: el editor de las lecciones y Rayos C# ya hacen lo mismo). Se generan con `npm run compilador`.
- **Las salidas de los ejemplos se precalculan al compilar el sitio**, y la compilación falla si un ejemplo no compila o si su salida no coincide con la de la lección.
- El motor se descarga cuando el alumno edita un ejemplo o abre un Laboratorio. Se precarga en segundo plano solo con buena conexión y sin ahorro de datos. La meta era recortarlo a unos 5–6 MB con brotli.
- **Recorte del motor (2026-12-13):** de 12,7 MB a 8,2 MB de descarga.
  - `PublishTrimmed` en modo `partial` (solo se recortan los ensamblados del framework; Roslyn y el motor quedan enteros). Los 30 ensamblados detrás de las referencias del alumno se conservan enteros con `TrimmerRootAssembly` (calculados siguiendo los reenvíos de tipos de las 28 referencias de `herramientas/compilador.mjs`); se mantienen activados la serialización JSON por reflexión, `NullabilityInfoContext`, los atributos y el soporte del depurador. Ensamblados .NET: de 8,9 a 6,1 MB; de 220 archivos pedidos a 70.
  - Las 28 referencias viajan en un solo paquete gzip con huella en el nombre (`refs.<huella>.paquete`), que el worker descomprime con `DecompressionStream`: de 2,5 MB sin comprimir (un `.bin` no lo comprime el host) a 0,85 MB.
  - Verificado ejecutando los 398 ejemplos en el motor del navegador con y sin recorte: mismas salidas, salvo dos que miden tiempos. También JSON por reflexión, Regex, `dynamic`, árboles de expresión, BigInteger, SIMD, canales, PLINQ, la cultura tr-TR, diagnósticos, autocompletado y Rayos.
  - La meta de 5–6 MB no se alcanza sin quitarle cosas al alumno: el piso fijo es ~5,3 MB (Roslyn 2,8 + CoreLib 1,3 + runtime 1,0 + ICU 0,2). El ICU que pide el runtime es siempre `icudt_no_CJK` (el EFIGS, más chico, no trae tr-TR, que usa una lección); la precarga calentaba el EFIGS por error y se corrigió.
  - Si se agrega una referencia al alumno, hay que agregar su implementación a los `TrimmerRootAssembly` del `.csproj`.
- **Editor:** CodeMirror 6 (modo `clike`, C#), con los diagnósticos de Roslyn en vivo: subrayado y mensaje en español.
- **Autocompletado (2026-12-13):** con el `SemanticModel` de Roslyn (`LookupSymbols`), en `motor/Compilador/Completar.cs`. No se usa el `CompletionService` de Roslyn porque vive en `Microsoft.CodeAnalysis.Features` (más Workspaces y MEF) y sumaría varios MB al motor. Sugiere miembros tras `expr.` / `expr?.` (con métodos de extensión como LINQ), miembros estáticos tras `Tipo.`, espacios de nombres tras `using`, tipos tras `new`, y lo visible más palabras clave en el resto; nada dentro de comentarios ni cadenas. Las sobrecargas se agrupan («+N sobrecargas»). Sin «expr.» delante, el motor filtra por la primera letra para no mandar miles de nombres. Reemplaza (`override`) la lista de palabras clave del modo `clike`. El worker hace una consulta de práctica cuando queda libre tras cargar: la primera sugerencia baja de ~4,5 s a ~0,4 s.

## Páginas

Glosario, Mi progreso (con exportar e importar), buscador (Pagefind), Novedades por versión (C# 8–15 y .NET 5–11), Errores del compilador, **Rayos C#** (editor libre con las pestañas Salida, Árbol de sintaxis e IL; el IL lo desensambla el propio motor con `System.Reflection.Metadata`, que Roslyn ya trae: no hizo falta ILSpy ni descargar nada más) y el mapa «¿Qué puedo construir con C#?».

## Proyectos

Después de la fase 1: proyectos guiados en el navegador (varios archivos y pruebas por paso) y proyectos descargables en `.zip` con su solución y pruebas xUnit, para resolver con `dotnet test`.

## Fases

- **Fase 1, corte vertical:** la infraestructura, las secciones 0 a 3, «El viaje completo» y «Memoria y recolector de basura» con sus animaciones GSAP, y la línea de tiempo de la historia.
- Después se completa en orden.

## Diseño

- 10 bocetos en `docs/bocetos/`, cada uno con una metáfora distinta. Todos tienen **modo claro y oscuro**: siguen `prefers-color-scheme` y tienen un botón para cambiar.
- **2026-12-13: el sitio queda solo en modo oscuro.** Se quitó el modo claro (paleta, botón y script de arranque). En su lugar, arriba a la derecha va el acceso a **Proyectos**.
- **2026-12-13: paleta «Violeta + ámbar».** Se probaron 30 paletas. El violeta (el color con que se asocia C#, sin copiar la marca) es el protagonista: botones, títulos destacados, logo, la línea «El lenguaje» y las palabras clave del código. Pero no lo abarca todo: fondo, marcos, bordes y textos van en grafito neutro, y el ámbar se queda con los gráficos, los circuitos y la línea «Por dentro»; celeste para «Historia».
- Se puede usar el violeta como guiño, pero **nada del logo ni de la marca oficial de Microsoft ni de .NET**.
- GSAP solo donde una animación explica más que un texto.
- El logo, el favicon y los fondos se deciden después de elegir un boceto.

## Publicación

`https://domina-csharp.pages.dev` en Cloudflare Pages. El código va bajo MIT (`LICENSE`) y el contenido bajo CC BY 4.0 (`LICENSE-CONTENIDO.md`), con créditos de terceros para Roslyn y el runtime de .NET (MIT, .NET Foundation).

## Implementación (fase 1, diciembre de 2026)

- **Diseño elegido:** boceto 03 «placa de circuito», paleta A (azul marino y dorado), logo 2 (chip con C#), favicon 1, fondo 3 (pistas con pulso, tenue) y tipografía Oxanium, Inter y Fira Code. Sin hero: el menú de la línea siempre a la izquierda.
- **Sin ligaduras en el código:** Fira Code dibujaría `<=` como `≤` y `0x` como `0×`. Quien aprende tiene que ver lo que escribe, así que se desactivan en todo lo monoespaciado, incluidos los textos de los SVG.
- **Ejemplos verificados:** cada `<Ejemplo>` sale de `src/ejemplos/<carpeta>/<id>.cs` con su `.salida` real, generada por `npm run ejemplos` con el SDK de .NET 11. El build falla si un ejemplo cambió y no se volvió a verificar (`--comprobar`). Opcionales: `.entrada` (stdin, se ve en la salida como en una terminal) e `.inicio` (código inicial de un laboratorio).
- **Ejemplos que dependen del GC** (generaciones, `WeakReference`, bytes asignados) llevan `fijo`: en WebAssembly corre el GC de Mono y la salida sería distinta.
- **Tipos de ejercicio:** los de domina-web (Opciones, Escribe, Ordena, Detective) más `PrediceSalida` (escribir la salida de un ejemplo) y `Laboratorio` (escribir código y ejecutarlo en el motor hasta que la salida coincida).
- **Animaciones GSAP:** `ViajeCodigo` (de Program.cs a la CPU), `CicloCpu` (buscar, decodificar, ejecutar con registros reales), `RecolectorGc` (asignar, marcar, compactar, promover) y, para la historia, `Cronologia` (hitos que aparecen al bajar) y `MapaEras` (las ramas de .NET en el tiempo). Todas respetan `prefers-reduced-motion` y en móvil se desplazan en horizontal.
- **Temario completo, enlaces solo a lo publicado:** el menú, el glosario y la página de progreso muestran todo el temario, pero las lecciones que aún no existen aparecen como «en camino», sin enlace.
- **Retos:** cada sección termina en `tema: reto` con `<Ejercicios enLinea>`, mezclando ejercicios de toda la sección.
- **Reportes:** cada lección enlaza al formulario `1-error-leccion.yml` del repo `renzoov/domina-csharp`, con la página ya completada.

## Implementación (después de la fase 1)

- **Temario completo:** las 30 secciones de las tres líneas están publicadas, cada una con su reto.
- **Referencias del motor:** a las del principio se sumaron `System.Linq.Expressions`, `System.Linq.Queryable`, `System.Linq.Parallel`, `Microsoft.CSharp` (para `dynamic`), `System.Reflection.Primitives`, `System.Reflection.Emit`, `System.Reflection.Metadata` y `System.Runtime.Loader`. Se agregan en `REFERENCIAS` de `herramientas/compilador.mjs`, y el verificador usa la misma lista (`public/compilador/refs.json`).
- **`allowUnsafe`** está activado en los dos motores, para las lecciones de punteros. En un proyecto real hace falta `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>`.
- **Ejemplos `fijo` además de los del GC:** los que usan hilos reales, muestran IDs de hilos o dependen de tiempos (el WebAssembly del sitio tiene un solo hilo), los que miden asignaciones y los que leen detalles de CoreCLR (MethodTable, ensamblados cargados, arranque, JIT).
- **Lo que el motor del navegador no puede ejecutar va en bloques de código, no en `<Ejemplo>`:** los generadores de código (`[GeneratedRegex]`, `[JsonSerializable]`, `[LibraryImport]`), un `StackOverflow` (mata al verificador y al worker), BenchmarkDotNet y P/Invoke. Las salidas de esos bloques salieron de ejecuciones reales con el SDK 11.0.101.
- **Datos reales en «Por dentro»:** los tamaños de `bin/`, el `runtimeconfig.json` y el `deps.json`, la salida de `DOTNET_JitDisasm` y `DOTNET_JitDisasmSummary` y los tiempos de arranque (normal, ReadyToRun y Native AOT) son de pruebas en Windows 10 x64, y la lección dice dónde se midieron.
- **El verificador compila en Debug:** el IL que muestran los ejemplos tiene `nop` y variables de más, y las lecciones lo aclaran.
- **Runtime Async** se activa con `<Features>runtime-async=on</Features>` (o `#:property Features=runtime-async=on`). Medido: una traza después de un `await` pasó de 12 a 9 frames.
- **Indexadores de extensión:** un indexador propio del tipo tiene prioridad, así que uno de extensión sobre `string` no se usa nunca (CS1501). La lección lo enseña con un error real y usa tipos sin indexador.
- **Novedades por versión** es una lista curada a mano en `src/pages/novedades.astro`; cada novedad enlaza solo si la lección la trata de verdad.
- **Errores del compilador** muestra cada mensaje en español (como lo ve el editor, que carga los recursos `es` de Roslyn) y en inglés. Los dos se obtuvieron compilando el ejemplo de cada error con Roslyn 5.
- **Rayos C#** (`/rayos`): `Compilador.Rayos` devuelve el árbol de sintaxis (claves cortas, hasta 4000 nodos) y el IL desensamblado por `motor/Compilador/Rayos.cs`. El código se guarda en `localStorage`.
- **Animaciones por pasos con `AnimPasos`** (`src/components/AnimPasos.astro`): cada animación es un SVG con piezas `data-k` y una lista de pasos que dice qué cambia de cada pieza (posición, opacidad, estado, texto, atributos). Los cambios se acumulan, así que se puede ir y volver; respeta `prefers-reduced-motion` y se maneja con las flechas del teclado. Con esta base están, en `src/components/anim/`: pila y heap, boxing, la máquina de estados de `async`, Runtime Async antes y después, LINQ diferido, del texto al árbol de sintaxis, la pila de evaluación del IL, del precode al código máquina y la compilación por niveles.
- **Precarga del motor** (`src/scripts/precarga.ts`): en las páginas con un ejemplo editable, cuando la página ya cargó y el navegador está ocioso, se bajan a la caché HTTP los archivos que pide el runtime (la lista sale del JSON de arranque que trae `dotnet.js`, más `refs/`). No se arranca el runtime. No corre con ahorro de datos ni en 2G/3G, y se detiene si el motor arranca. Medido con la red limitada a 40 Mbps: el editor pasó de 20,5 s a 4,7 s hasta estar listo, con 213 de 220 archivos desde la caché.

## Proyectos (grill del 2026-12-13)

- **Dónde:** sección propia `/proyectos` (galería por nivel; los que no tienen guía, «Próximamente») y cada proyecto enlazado desde el reto de la sección a partir de la cual ya se puede hacer.
- **Cuántos:** 20: 12 en el navegador (fácil e intermedio, secciones 2–14), 6 descargables (avanzado: archivos, async con E/S, concurrencia real, rendimiento, Roslyn, memoria) y 2 finales (descargables).
- **En el navegador:** varios archivos con pestañas (el mismo editor, con diagnósticos y autocompletado), guía por pasos con pistas, y «Comprobar» que compila el código del alumno con pruebas ocultas en C# (un mini Assert propio, parecido a xUnit) y las corre en el motor. El paso siguiente se abre al pasar el actual. Código y avance se guardan en el navegador; se pueden descargar los archivos. `Program.cs` es solo para probar a mano: las pruebas usan las clases de los otros archivos.
- **Descargables:** `.zip` con una solución `src/` + `tests/` (xUnit), métodos con `NotImplementedException` y `// TODO`, README en español. La solución en otro `.zip`, detrás de un aviso. «Lo terminé» se marca a mano. `npm run proyectos` verifica (en una máquina con el SDK) que la solución pase todas las pruebas y que el inicio compile y falle, y arma los `.zip`; el build comprueba que nada cambió sin volver a verificar.
- **Catálogo:** 1 Adivina el número (2) · 2 Dividir la cuenta (3) · 3 Boletín de notas (4) · 4 Validador de contraseñas (5) · 5 Agenda de contactos (6) · 6 Figuras y áreas (7) · 7 Inventario de tienda (8) · 8 Máquina expendedora (9) · 9 Calculadora de expresiones (10) · 10 Cola de prioridad genérica (11) · 11 Sistema de alertas (12) · 12 Análisis de ventas (14) · 13 Conversor de CSV a JSON (16) · 14 Descargador concurrente (18) · 15 Cola de trabajos (19) · 16 Lector de logs sin asignaciones (20) · 17 Tu propio analizador de Roslyn (21) · 18 Detective de memoria (28) · 19 Final: Gestor de tareas de consola (22) · 20 Final: Inspector de ensamblados (27). Entre paréntesis, la sección desde la que se enlaza.
- **Primera tanda:** la infraestructura (galería, editor multiarchivo con pruebas, `.zip`) y los proyectos 1, 2, 3 y 13. Después, tandas de 3 o 4 en orden.

## Diseño de la página de cada proyecto (2026-12-13)

Se compararon 10 maquetas por tipo (navegador y descargable) con el contenido real de cada proyecto, y se eligió una por proyecto. Queda en el campo `diseno` de `src/data/proyectos.ts`.

| Diseño | Proyectos |
|---|---|
| Taller (guía a la izquierda, editor a la derecha, pruebas debajo) | 1, 2 |
| Banco de pruebas (chips de pasos, editor, un LED por prueba) | 3, 4, 5 |
| Escena viva (un dibujo del programa que reacciona a las pruebas) | 6, 8, 10, 11 · descargables 14, 18 |
| Ficha técnica (plano azul con la tabla de casos) | 7, 12 |
| Misión (tarjeta de misión con checks y barra de avance) | 9 |
| Explorador (árbol de archivos de la solución) | 13 |
| Carátula (como la caja de un juego) | 15, 16 |
| Terminal (la salida de `dotnet test`) | 17 |
| Ficha de descarga (botón, pasos y tareas marcables) | 19 |
| Tablero (recuadros con los números del proyecto) | 20 |

Que cada proyecto tenga su diseño hace que no se sientan como la misma plantilla repetida; la base (editor, pruebas, guía) es común.

## Proyectos del navegador: cómo están hechos (2026-12-13)

- Cada proyecto vive en `src/proyectos/<slug>/`: `guia.ts` (pasos, consignas, pistas), `inicio/` (código con el que empieza el alumno), `pruebas/PasoN.cs` (pruebas ocultas de cada paso) y `solucion/` (solo para comprobar).
- «Comprobar» compila los archivos del alumno con las pruebas de los pasos 1..actual y las corre en el motor (`Compilador.Probar`). El Program.cs del alumno sigue siendo el punto de entrada; el ejecutor de pruebas se llama por reflexión.
- Para los programas de consola, `Programa.Correr("50", "25")` corre su Program.cs «escribiendo» esas líneas y devuelve lo que mostró. Si pide una línea de más, se corta ahí.
- `npm run proyectos` (y el build) comprueba con el mismo motor de WebAssembly, en Node, que la solución pase todo y que el código de inicio todavía no pase el paso 1.
- El progreso de cada proyecto (código y paso) se guarda en localStorage (`domina-csharp:proyecto:<slug>`); al terminar se marca `proyecto:<slug>` en el progreso general.
- La sección Proyectos no tiene el menú lateral de las lecciones: va a todo el ancho, con un botón ámbar «Volver al curso» junto al título.
- Las fuentes usan `font-display: optional` y se precargan las siete: no hay cambio de fuente (parpadeo) al abrir una página.

## Diseños Escena viva, Ficha técnica y Misión (2026-12-13)

- **Escena viva** (6, 8, 10, 11): cada proyecto trae su dibujo en `src/proyectos/<slug>/Escena.astro`. Las piezas con `data-paso="N"` reciben `.actual`, `.hecho` o `.mal` según el avance y el último «Comprobar».
- **Ficha técnica** (7, 12): la guía es un plano cuadriculado y las pruebas del paso, una tabla de casos («cumple» / «no cumple»).
- **Misión** (9): las pruebas son objetivos para tachar, hay una barra de experiencia del proyecto entero y los textos hablan de misiones.
- Al ejecutar, cuando se acaba la caja de la consola, `ReadLine()` devuelve `null` una vez (así termina un `while (Console.ReadLine() is { } linea)`); si el programa vuelve a pedir, se corta con un aviso.

## Proyectos descargables (13 a 20, 2026-12-13)

- Cada uno es una solución .NET (`.slnx`) en `src/proyectos/<slug>/`: `inicio/` es lo que se descarga (con `src/`, `tests/` en xUnit y un README), `solucion/` solo trae los archivos que cambian, y `descarga.ts` es la guía (tipo `GuiaDescarga`): tareas, cada una con su archivo, su clase de pruebas y dos pistas.
- `herramientas/descargables.mjs --verificar [filtro]` (`npm run descargables`) copia `inicio/`, corre `dotnet test` (tiene que compilar y fallar), pone `solucion/` encima (solo puede reemplazar archivos que ya existen) y vuelve a correrlo (tiene que pasar todo). Arma `public/descargas/<slug>.zip` y `<slug>-solucion.zip` con su propio escritor de zip, siempre iguales para el mismo contenido, y anota en `verificado.json` la huella, la cantidad de pruebas y el tamaño de los .zip. El build (`npm run build`) no corre `dotnet`: solo comprueba que la huella coincida, así que tocar un archivo de un descargable obliga a volver a verificarlo.
- Solo cuentan como error de compilación las líneas `error CS…` que terminan con el proyecto entre corchetes: los mensajes de una prueba pueden contener «error CS…» (el analizador de Roslyn compila código adentro de sus pruebas).
- La página (`src/components/proyectos/Descargable.astro` y `src/scripts/descarga.ts`) no corre nada: el alumno marca a mano las tareas que ya pasan, se guarda en `localStorage` (`domina-csharp:descarga:<slug>`), y «Lo terminé» marca el proyecto como resuelto. Los nombres de las pruebas se leen de los `DisplayName` de `inicio/tests/**/<Clase>.cs`.
- Seis portadas: ficha-descarga (19), terminal (17, la salida de `dotnet test` que pasa a verde), explorador (13, el árbol de archivos con los `TODO`), escena (14, 18), carátula (15, 16; con el dibujo de `Escena.astro` en el frente) y tablero (20).
- Todos apuntan a `net11.0` con el SDK 11.0.101. El analizador de Roslyn (17) es `netstandard2.0` y usa Roslyn 5.12.0, la del compilador de ese SDK: una más nueva no cargaría en `dotnet build`. BenchmarkDotNet 0.15.8 (16) todavía no reconoce .NET 11, así que el benchmark corre con `[InProcess]`.
- Las pruebas que miden memoria usan `GC.GetAllocatedBytesForCurrentThread()` después de una vuelta de calentamiento; las de fugas crean el objeto en un método `NoInlining` y miran una `WeakReference`, porque en Debug el JIT mantiene vivas las variables hasta el final del método. La prueba de memoria del servidor (18) corre sin paralelismo, porque `GC.GetTotalMemory` mide todo el proceso. La de carreras (15) hace salir a los 8 hilos juntos con un `ManualResetEventSlim`: si no, cada uno termina antes de que arranque el siguiente y la carrera no aparece.
