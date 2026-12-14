# domina.csharp

**C# de cero a C# 15, y lo que pasa por dentro.** Un curso gratis, en español y sin cuentas, con ejemplos que se compilan y se ejecutan en el navegador: Roslyn y el runtime de .NET 11 corren en WebAssembly, sin servidor.

**Sitio:** https://domina-csharp.pages.dev

![Portada de domina.csharp: el título «C# hasta el último transistor», el menú del curso y la animación del viaje del código](docs/imagenes/portada.jpg)

## Contenido

- [Qué tiene el curso](#qué-tiene-el-curso)
- [El temario](#el-temario)
- [C# que corre en tu navegador](#c-que-corre-en-tu-navegador)
- [Ver lo que pasa por dentro](#ver-lo-que-pasa-por-dentro)
- [Ejercicios](#ejercicios)
- [Proyectos](#proyectos)
- [Páginas de apoyo](#páginas-de-apoyo)
- [Cómo está hecho](#cómo-está-hecho)
- [Trabajar en el proyecto](#trabajar-en-el-proyecto)
- [Estructura del repositorio](#estructura-del-repositorio)
- [Reportar un error](#reportar-un-error)
- [Licencia](#licencia)

## Qué tiene el curso

| | |
|---|---|
| **3 líneas** | El lenguaje (de cero a C# 15), Por dentro (Roslyn, ensamblados, IL, CLR, JIT y GC) e Historia de .NET |
| **30 secciones** | Cada una termina con un reto y una autoevaluación |
| **189 lecciones** | Cortas, con analogías, recuadros «Bajo el capó» y ejercicios al final |
| **407 ejemplos** | Todos compilados y ejecutados de verdad: la salida que muestra la lección es la real |
| **20 proyectos** | 12 se resuelven en el navegador, paso a paso; 8 se descargan como solución de .NET con pruebas xUnit |

El progreso (lecciones leídas, ejercicios y proyectos resueltos) se guarda solo en el navegador. No hay registro ni servidor. Desde «Mi progreso» se puede exportar e importar.

## El temario

![El temario de la línea «El lenguaje», con las secciones y su avance](docs/imagenes/temario.jpg)

**Línea 1 · El lenguaje** (secciones 0 a 22)

| # | Sección | Lecciones | # | Sección | Lecciones |
|---|---|---|---|---|---|
| 0 | Antes de empezar | 6 | 12 | Delegados, lambdas y eventos | 7 |
| 1 | Fundamentos | 8 | 13 | Extensiones | 3 |
| 2 | Control de flujo | 6 | 14 | Iteradores y LINQ | 7 |
| 3 | Métodos | 6 | 15 | Texto, fechas y datos | 7 |
| 4 | Colecciones | 6 | 16 | Recursos | 4 |
| 5 | Errores y excepciones | 5 | 17 | Estilo funcional | 5 |
| 6 | Clases y objetos | 8 | 18 | Asincronía | 11 |
| 7 | Herencia, interfaces y polimorfismo | 7 | 19 | Concurrencia y paralelismo | 9 |
| 8 | Valor y referencia | 9 | 20 | Alto rendimiento | 9 |
| 9 | Pattern matching | 5 | 21 | Metaprogramación | 5 |
| 10 | Uniones (C# 15) | 6 | 22 | Escribir buen C# | 4 |
| 11 | Genéricos | 5 | | | |

**Línea 2 · Por dentro** (secciones 23 a 28): El viaje completo · Roslyn, el compilador · El ensamblado · El CLR · JIT y AOT · Memoria y recolector de basura.

**Línea 3 · Historia** (sección 29): La evolución de .NET, de .NET Framework 1.0 a .NET 11 y de C# 1 a C# 15.

![La línea «Historia de .NET» con sus seis lecciones](docs/imagenes/historia.jpg)

Las lecciones del lenguaje traen recuadros **«Bajo el capó»** que adelantan qué pasa por dentro y enlazan a la lección de la línea 2 que lo explica a fondo. Las novedades llevan una insignia con su versión (C# 8 a C# 15).

Quedan fuera a propósito ASP.NET Core, Blazor, EF Core y la inyección de dependencias: el curso es el lenguaje y el runtime.

![Una lección: «Operadores y conversiones propios», con su ejemplo de código y su salida](docs/imagenes/leccion.jpg)

## C# que corre en tu navegador

Cada ejemplo tiene un botón **«Editar y ejecutar»**. Al pulsarlo se abre un editor con el compilador real: se puede cambiar el código y volver a ejecutarlo, sin instalar nada.

![Un ejemplo abierto en el editor: se agregó una línea y la salida muestra el resultado](docs/imagenes/editor.jpg)

Mientras escribes, Roslyn compila en segundo plano y subraya los errores con su mensaje en español, igual que en Visual Studio. También hay autocompletado, calculado con el modelo semántico de Roslyn.

![El editor marcando un error CS8803 en la línea donde se agregó código](docs/imagenes/editor-errores.jpg)

El motor (unos 8 MB) se descarga solo cuando hace falta: al abrir un editor, un laboratorio o un proyecto. Con buena conexión se precarga en segundo plano mientras lees.

## Ver lo que pasa por dentro

**Animaciones paso a paso** para lo que se entiende mejor viéndolo: el viaje del código de `Program.cs` a la CPU, la pila y el heap, el recolector de basura, `async`, el JIT…

![El viaje del código: Program.cs, Roslyn, App.dll, dotnet, el CLR, el JIT y la CPU, en el paso en que el CLR carga el ensamblado](docs/imagenes/viaje-del-codigo.jpg)

![El recolector de basura marcando qué objetos de la generación 0 siguen vivos y cuáles son basura](docs/imagenes/recolector.jpg)

**Rayos C#** es un editor libre con tres pestañas: lo que escribe el programa, el árbol de sintaxis que arma Roslyn y el IL que emite. El IL lo desensambla el propio motor en el navegador.

![Rayos C#: un programa a la izquierda y su IL a la derecha](docs/imagenes/rayos.jpg)

## Ejercicios

Al final de cada lección hay ejercicios de varios tipos:

| Tipo | Qué hace el alumno |
|---|---|
| **Laboratorio** | Escribe código en el editor y unas pruebas lo comprueban con el compilador real |
| **Predice la salida** | Lee un programa y escribe qué va a mostrar |
| **Ordena la salida** | Pone en orden lo que va a pasar, por ejemplo con hilos o `async` |
| **Detective** | Encuentra por qué un programa no compila (errores `CS####` reales) o por qué falla |
| **Elige la respuesta** | Opción múltiple, con una explicación al responder |
| **Sé el CLR** | Hace de runtime: elige qué hace el CLR en cada línea y ve cómo cambian la pila y el heap |
| **Autoevaluación** | Cuatro preguntas al principio de cada reto, con las lecciones que conviene repasar |

![Ejercicio «Sé el CLR»: el código de boxing, la pila y el heap, y la pregunta de qué hace el CLR en la línea resaltada](docs/imagenes/se-el-clr.jpg)

## Proyectos

Veinte programas completos para juntar lo aprendido. Cada reto de sección avisa cuando se desbloquea uno.

![La página de Proyectos con las tarjetas de los proyectos fáciles](docs/imagenes/proyectos.jpg)

**Del navegador (1 a 12).** Tienen varios archivos y se resuelven en el sitio, paso a paso. Cada paso se comprueba con pruebas automáticas que corren en el mismo motor.

![El proyecto «Adivina el número»: los pasos a la izquierda, el editor con varios archivos y la consola](docs/imagenes/proyecto-navegador.jpg)

**Descargables (13 a 20).** Son una solución de .NET en un `.zip`, con pruebas xUnit, para abrir en tu editor y resolver con `dotnet test`. Cada uno trae su solución en otro `.zip`.

![El proyecto descargable «Inspector de ensamblados»: el botón de descarga, las pruebas y la lista de tareas](docs/imagenes/proyecto-descargable.jpg)

| # | Proyecto | Nivel | Practica |
|---|---|---|---|
| 1 | Adivina el número | Fácil | bucles, `if`, `Random` |
| 2 | Dividir la cuenta | Fácil | `decimal`, métodos, tuplas |
| 3 | Boletín de notas | Fácil | `List`, `Dictionary`, promedios |
| 4 | Validador de contraseñas | Fácil | reglas, excepciones, resultados |
| 5 | Agenda de contactos | Fácil | clases, propiedades, `required` |
| 6 | Figuras y áreas | Intermedio | clases abstractas, interfaces, polimorfismo |
| 7 | Inventario de tienda | Intermedio | records, structs, igualdad |
| 8 | Máquina expendedora | Intermedio | `switch`, patrones, estados |
| 9 | Calculadora de expresiones | Intermedio | `union`, tokens, recursión |
| 10 | Cola de prioridad genérica | Intermedio | genéricos, restricciones, montículo |
| 11 | Sistema de alertas | Intermedio | eventos, delegados, closures |
| 12 | Análisis de ventas | Intermedio | LINQ: filtrar, agrupar, unir |
| 13 | Conversor de CSV a JSON | Avanzado · descargable | streams, JSON, cultura |
| 14 | Descargador concurrente | Avanzado · descargable | `HttpClient`, `WhenAll`, cancelación |
| 15 | Cola de trabajos | Avanzado · descargable | `Channel`, hilos, `Interlocked` |
| 16 | Lector de logs sin asignaciones | Avanzado · descargable | `Span`, `ArrayPool`, BenchmarkDotNet |
| 17 | Tu propio analizador de Roslyn | Avanzado · descargable | analizadores y code fixes |
| 18 | Detective de memoria | Avanzado · descargable | GC, `dotnet-counters`, fugas |
| 19 | Gestor de tareas de consola | Final · descargable | todo el lenguaje, JSON, xUnit |
| 20 | Inspector de ensamblados | Final · descargable | metadatos, IL, Native AOT |

## Páginas de apoyo

- **Rayos C#:** el editor libre con salida, árbol de sintaxis e IL.
- **Novedades por versión:** qué trajo cada versión, de C# 8 a C# 15 y de .NET 5 a .NET 11.
- **Errores del compilador:** los `CS####` más comunes, explicados.
- **¿Qué puedo construir?:** un mapa de lo que se hace con C# (web, APIs, escritorio, móvil, juegos, nube, datos e inteligencia artificial).
- **Glosario:** cada término con su nombre en español y en inglés.
- **Mi progreso:** el avance por sección, con exportar e importar.
- **Buscador:** búsqueda en todo el curso, sin servidor (Pagefind).

En el teléfono el sitio funciona igual, con el menú plegado:

<p align="center"><img src="docs/imagenes/movil.jpg" alt="La lección «Depurar» vista en un teléfono" width="320"></p>

## Cómo está hecho

| Parte | Con qué |
|---|---|
| Sitio | [Astro](https://astro.build) con salida estática, lecciones en MDX |
| Motor de C# | [Roslyn](https://github.com/dotnet/roslyn) y el runtime de [.NET 11 para WebAssembly](https://github.com/dotnet/runtime), en un Web Worker |
| Editor | [CodeMirror 6](https://codemirror.net), con diagnósticos y autocompletado de Roslyn |
| Código de las lecciones | [Shiki](https://shiki.style) |
| Animaciones | [GSAP](https://gsap.com) |
| Buscador | [Pagefind](https://pagefind.app) |
| Tipografías | Oxanium, Inter y Fira Code |
| Publicación | Cloudflare Pages, que compila cada push a `main` |

Algunas decisiones:

- **Las salidas de los ejemplos se calculan antes, no se escriben a mano.** Cada ejemplo de `src/ejemplos/` tiene su `.salida` y se ejecuta con el motor real. El build falla si un ejemplo cambió y nadie lo volvió a verificar.
- **El sitio publicado no necesita .NET para compilarse.** El motor ya compilado está en `public/compilador/` dentro del repositorio, porque Cloudflare no tiene el SDK de .NET. Lo que necesita el SDK (verificar ejemplos, proyectos y descargables) se hace en local y deja una huella en el repositorio, que el build comprueba.
- **El motor está recortado** de 12,7 MB a 8,2 MB sin quitarle nada al alumno: trimming parcial del framework y las referencias de compilación en un solo paquete gzip.
- **Solo modo oscuro**, con la paleta violeta y ámbar. Nada del logo ni de la marca de Microsoft o de .NET.

El detalle de cada decisión está en [`docs/decisiones.md`](docs/decisiones.md) y el temario completo en [`docs/temario.md`](docs/temario.md).

## Trabajar en el proyecto

### Requisitos

- **Node.js 22.23.4 o más nuevo**, para el sitio.
- **SDK de .NET 11**, solo para recompilar el motor o verificar ejemplos y proyectos. Para escribir lecciones que no cambian ejemplos no hace falta.

### Comandos

```bash
npm install
npm run dev            # el sitio en http://localhost:4321
npm run build          # comprueba ejemplos y proyectos, arma el sitio en dist/ y el índice del buscador
npm run preview        # sirve dist/ para revisarlo antes de publicar
npx astro check        # revisa los tipos
```

Los que necesitan el SDK de .NET:

| Comando | Qué hace |
|---|---|
| `npm run compilador` | Compila el motor (Roslyn + runtime en WebAssembly) y lo copia a `public/compilador/` |
| `npm run ejemplos` | Compila y ejecuta los ejemplos nuevos o cambiados. Si un ejemplo no tiene `.salida`, la escribe para que la revises. Con `-- --todos`, ejecuta todos |
| `npm run proyectos` | Comprueba los proyectos del navegador: la solución pasa todos los pasos, el código de inicio compila y el paso 1 todavía no pasa |
| `npm run descargables` | Para cada proyecto descargable, corre `dotnet test` sobre el inicio (tiene que fallar) y sobre la solución (tiene que pasar), y arma los `.zip` |

### Agregar una lección

1. Agrega el título en `src/data/temario.ts`, en su sección y en su lugar. Los números de lecciones se calculan solos.
2. Crea `src/content/lecciones/<línea>/<sección>/<tema>.mdx` con su frontmatter (`titulo`, `linea`, `seccion`, `tema`, `minutos`, `resumen`, `intro`).
3. Para cada ejemplo, crea `src/ejemplos/<número de sección>/<nombre>.cs` y muéstralo con `<Ejemplo id="…" />`.
4. Corre `npm run ejemplos`, revisa cada `.salida` que se genere y después `npm run build`.

## Estructura del repositorio

```txt
src/
  content/lecciones/   las lecciones en MDX: lenguaje/, por-dentro/ e historia/, una carpeta por sección
  ejemplos/            los ejemplos de C# con su .salida (y .entrada), y verificados.json
  data/                temario.ts, proyectos.ts y sitio.ts (direcciones del sitio)
  proyectos/           cada proyecto: guía, código de inicio, pruebas y solución
  components/          Ejemplo, Nota, BajoElCapo, las animaciones y ejercicios/
  pages/               las rutas del sitio
  scripts/             el editor, el worker del motor, la precarga y el progreso
motor/
  Compilador/          el motor que corre en el navegador: compila, ejecuta, diagnostica, autocompleta y desensambla IL
  Ejecutor/            compila y ejecuta los ejemplos como el motor del navegador, pero en .NET nativo, para verificarlos
herramientas/          compilador.mjs, ejemplos.mjs, proyectos.mjs y descargables.mjs
public/compilador/     el motor ya compilado, que sirve el sitio
docs/                  decisiones, temario, bocetos de diseño e imágenes de este README
```

## Reportar un error

Al final de cada lección y de cada proyecto hay un enlace **«Avísame en GitHub»** que abre el formulario de errores con la página ya completada. También se puede abrir uno directamente en [Issues](https://github.com/renzoov/domina-csharp/issues/new/choose): error en una lección o proyecto, error del sitio o sugerencia.

## Licencia

- **El código** (el sitio, el motor, las herramientas, los ejemplos y los proyectos) va bajo la licencia [MIT](LICENSE). Los ejemplos se pueden copiar en cualquier programa.
- **El contenido** (el texto de las lecciones, las guías de los proyectos, las ilustraciones y las imágenes) va bajo [CC BY 4.0](LICENSE-CONTENIDO.md): se puede compartir y adaptar, también con fines comerciales, dando crédito.

Roslyn y el runtime de .NET son de la .NET Foundation, con licencia MIT. Los créditos completos están en la página [Créditos y licencias](https://domina-csharp.pages.dev/creditos). C#, .NET y Visual Studio son marcas de Microsoft; este sitio no está afiliado a Microsoft.

---

Hecho por [@renzoov](https://github.com/renzoov).
