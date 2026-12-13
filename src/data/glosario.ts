// Glosario: cada término con su nombre en inglés (si se usa otro), una definición corta y la lección
// que lo explica. La primera aparición de cada término en una lección enlaza aquí
// (src/lib/enlaces-glosario.mjs). Orden alfabético en la página; aquí da igual.

export interface Termino {
  /** Término tal como aparece en el texto */
  t: string;
  /** Nombre en inglés, si en la documentación se usa otro */
  en?: string;
  /** Definición en una o dos frases */
  def: string;
  /** Lección que lo explica */
  ruta: string;
}

const L0 = '/lenguaje/antes-de-empezar';
const L1 = '/lenguaje/fundamentos';
const L2 = '/lenguaje/control-de-flujo';
const L3 = '/lenguaje/metodos';
const V = '/por-dentro/el-viaje-completo';
const M = '/por-dentro/memoria-y-gc';
const H = '/historia/la-evolucion-de-net';

export const GLOSARIO: Termino[] = [
  // Antes de empezar
  { t: '.NET', def: 'La plataforma donde corren los programas de C#: el runtime que los ejecuta, las librerías base y las herramientas (el SDK).', ruta: `${L0}/que-es-csharp-y-que-es-net` },
  { t: 'SDK', en: 'Software Development Kit', def: 'Lo que instalas para programar: el compilador, la CLI dotnet, las plantillas y un runtime para probar.', ruta: `${L0}/instalar-el-sdk` },
  { t: 'Runtime', def: 'Lo mínimo para ejecutar un programa ya compilado: el CLR y las librerías base. No incluye el compilador.', ruta: `${L0}/que-es-csharp-y-que-es-net` },
  { t: 'BCL', en: 'Base Class Library', def: 'Las librerías base de .NET: Console, List<T>, string, archivos, red, fechas y miles de tipos más.', ruta: `${L0}/que-es-csharp-y-que-es-net` },
  { t: 'CLI', en: 'Command-Line Interface', def: 'La herramienta de línea de comandos dotnet: crea, compila, ejecuta, prueba y publica proyectos.', ruta: `${L0}/proyectos-y-la-cli` },
  { t: 'Instrucciones de nivel superior', en: 'top-level statements', def: 'Código escrito directo en el archivo, sin clase ni método Main: el compilador arma el Main por ti.', ruta: `${L0}/tu-primer-programa` },
  { t: 'Proyecto', en: 'project (.csproj)', def: 'Archivo XML que describe qué compilar, para qué versión de .NET y con qué paquetes. Produce un ensamblado.', ruta: `${L0}/proyectos-y-la-cli` },
  { t: 'Solución', en: 'solution (.slnx)', def: 'Agrupa varios proyectos relacionados para compilarlos y abrirlos juntos.', ruta: `${L0}/proyectos-y-la-cli` },
  { t: 'NuGet', def: 'El gestor de paquetes de .NET: de ahí salen las librerías de terceros que agregas a un proyecto.', ruta: `${L0}/proyectos-y-la-cli` },
  { t: 'Diagnóstico', en: 'diagnostic', def: 'Un mensaje del compilador: error (no compila), advertencia (compila, pero algo huele mal) o información. Tiene un código como CS0029.', ruta: `${L0}/leer-un-error` },
  { t: 'Compilador', en: 'compiler', def: 'Programa que traduce código de un lenguaje a otro. En C#, Roslyn traduce C# a IL.', ruta: `${L0}/que-es-csharp-y-que-es-net` },
  // Fundamentos
  { t: 'Tipo', en: 'type', def: 'Lo que dice qué valores puede guardar una variable y qué operaciones admite: int, string, bool…', ruta: `${L1}/variables-y-tipos` },
  { t: 'Variable', def: 'Un nombre para un lugar en memoria donde se guarda un valor de un tipo fijo.', ruta: `${L1}/variables-y-tipos` },
  { t: 'Literal', def: 'Un valor escrito tal cual en el código: 42, 3.14, "hola", true.', ruta: `${L1}/variables-y-tipos` },
  { t: 'Coma flotante', en: 'floating point', def: 'Forma de guardar números con decimales en binario (float, double). Rápida, pero no representa exacto 0.1.', ruta: `${L1}/numeros` },
  { t: 'Desbordamiento', en: 'overflow', def: 'Cuando el resultado no cabe en el tipo: un int que pasa de 2 147 483 647 da la vuelta al negativo, salvo con checked.', ruta: `${L1}/desbordamiento` },
  { t: 'Interpolación', en: 'string interpolation', def: 'Meter expresiones dentro de un texto con $"Hola, {nombre}".', ruta: `${L1}/texto` },
  { t: 'Raw string', en: 'raw string literal', def: 'Texto entre tres comillas (""") que se escribe tal cual, sin escapar comillas ni barras.', ruta: `${L1}/texto` },
  { t: 'Inferencia de tipos', en: 'type inference', def: 'Cuando el compilador deduce el tipo por ti, como con var: el tipo sigue siendo fijo.', ruta: `${L1}/var-y-const` },
  { t: 'Cortocircuito', en: 'short-circuit', def: 'Con && y ||, el lado derecho solo se evalúa si hace falta.', ruta: `${L1}/booleanos-y-operadores` },
  // Control de flujo y métodos
  { t: 'Ámbito', en: 'scope', def: 'La parte del código donde un nombre existe. Una variable declarada en un bloque no existe fuera de él.', ruta: `${L2}/bloques-y-ambito` },
  { t: 'Expresión switch', en: 'switch expression', def: 'Un switch que devuelve un valor: valor switch { patrón => resultado, … }.', ruta: `${L2}/switch` },
  { t: 'Parámetro', en: 'parameter', def: 'Variable que un método declara para recibir datos. Lo que pasas al llamarlo es el argumento.', ruta: `${L3}/declarar-y-llamar` },
  { t: 'Sobrecarga', en: 'overloading', def: 'Varios métodos con el mismo nombre y distintos parámetros. El compilador elige cuál llamar.', ruta: `${L3}/sobrecarga` },
  { t: 'Recursión', en: 'recursion', def: 'Un método que se llama a sí mismo para resolver una versión más chica del problema.', ruta: `${L3}/funciones-locales-y-recursion` },
  { t: 'Tupla', en: 'tuple', def: 'Varios valores agrupados sin declarar un tipo: (int x, int y). Ideal para devolver más de un valor.', ruta: `${L3}/tuplas` },
  // El viaje completo
  { t: 'Roslyn', def: 'El compilador de C# (y Visual Basic). También es una librería: los editores la usan para colorear, sugerir y detectar errores.', ruta: `${V}/de-program-cs-a-la-cpu` },
  { t: 'IL', en: 'Intermediate Language (CIL, MSIL)', def: 'El lenguaje intermedio que guarda un .dll: instrucciones para una máquina de pila que no existe. El JIT lo traduce a código máquina.', ruta: `${V}/de-program-cs-a-la-cpu` },
  { t: 'Ensamblado', en: 'assembly', def: 'El archivo .dll que produce el compilador: IL, metadatos que describen cada tipo y un manifiesto.', ruta: `${V}/de-program-cs-a-la-cpu` },
  { t: 'Metadatos', en: 'metadata', def: 'Las tablas de un ensamblado que describen sus tipos, métodos y campos, y lo que usa de otros ensamblados.', ruta: `${V}/de-program-cs-a-la-cpu` },
  { t: 'CLR', en: 'Common Language Runtime', def: 'La máquina virtual de .NET: carga ensamblados, organiza la memoria, llama al JIT y recolecta la basura.', ruta: `${V}/de-program-cs-a-la-cpu` },
  { t: 'JIT', en: 'just-in-time compiler', def: 'El compilador que traduce IL a código máquina mientras el programa corre, la primera vez que se llama a cada método.', ruta: `${V}/de-program-cs-a-la-cpu` },
  { t: 'Host', def: 'El programa que arranca .NET: dotnet (o el .exe de tu app) busca el runtime correcto y lo carga.', ruta: `${V}/de-program-cs-a-la-cpu` },
  { t: 'Código máquina', en: 'machine code', def: 'Instrucciones en binario que la CPU ejecuta directamente. Cambian según el procesador: x64, Arm64…', ruta: `${V}/cpu-memoria-y-sistema-operativo` },
  { t: 'Registro', en: 'register', def: 'Una casilla de memoria dentro de la CPU, la más rápida que existe. Las instrucciones operan sobre registros.', ruta: `${V}/cpu-memoria-y-sistema-operativo` },
  { t: 'Proceso', en: 'process', def: 'Un programa en ejecución, con su propia memoria aislada que le da el sistema operativo.', ruta: `${V}/cpu-memoria-y-sistema-operativo` },
  { t: 'Hilo', en: 'thread', def: 'Una secuencia de ejecución dentro de un proceso, con su propia pila. Un proceso puede tener muchos.', ruta: `${V}/cpu-memoria-y-sistema-operativo` },
  { t: 'Máquina virtual', en: 'virtual machine', def: 'Un programa que ejecuta código escrito para una máquina imaginaria. El CLR es la de .NET.', ruta: `${V}/compilado-interpretado-y-maquina-virtual` },
  { t: 'Native AOT', en: 'ahead-of-time compilation', def: 'Publicar compilando todo a código máquina antes de ejecutar: arranca al instante, sin JIT, pero para un solo sistema y procesador.', ruta: `${V}/compilado-interpretado-y-maquina-virtual` },
  // Memoria
  { t: 'Pila', en: 'stack', def: 'Memoria de cada hilo donde viven las variables locales de los métodos en curso. Se libera sola al salir del método.', ruta: `${M}/pila-y-heap` },
  { t: 'Heap', en: 'managed heap', def: 'La memoria donde viven los objetos creados con new. La administra el recolector de basura.', ruta: `${M}/pila-y-heap` },
  { t: 'Tipo por valor', en: 'value type', def: 'Un tipo cuya variable guarda el dato mismo (int, double, struct). Al asignar se copia el dato.', ruta: `${M}/pila-y-heap` },
  { t: 'Tipo por referencia', en: 'reference type', def: 'Un tipo cuya variable guarda la dirección de un objeto en el heap (class, string, arrays). Al asignar se copia la dirección.', ruta: `${M}/pila-y-heap` },
  { t: 'Recolector de basura', en: 'garbage collector (GC)', def: 'La parte del CLR que encuentra los objetos que ya nadie usa y libera su memoria.', ruta: `${M}/marcar-y-compactar` },
  { t: 'Raíz', en: 'GC root', def: 'Un lugar desde donde se llega a los objetos vivos: variables locales, campos estáticos, registros de la CPU.', ruta: `${M}/marcar-y-compactar` },
  { t: 'Generación', en: 'generation', def: 'El GC separa los objetos por edad (0, 1 y 2): revisa seguido los jóvenes, que suelen morir pronto, y poco los viejos.', ruta: `${M}/generaciones` },
  { t: 'LOH', en: 'Large Object Heap', def: 'La zona del heap para objetos de 85 000 bytes o más. Se recolecta junto con la generación 2 y casi no se compacta.', ruta: `${M}/generaciones` },
  { t: 'Finalizador', en: 'finalizer', def: 'Método ~Clase() que el GC llama antes de liberar un objeto. Lento y sin orden garantizado: casi siempre conviene IDisposable.', ruta: `${M}/finalizacion-y-referencias-debiles` },
  { t: 'Fuga de memoria', en: 'memory leak', def: 'En .NET, un objeto que ya no necesitas pero que algo sigue referenciando, así que el GC no puede liberarlo.', ruta: `${M}/fugas-de-memoria` },
  // Historia
  { t: '.NET Framework', def: 'El .NET original (2002–2019), solo para Windows. Sigue en mantenimiento, en la versión 4.8.1.', ruta: `${H}/net-framework` },
  { t: '.NET Core', def: 'La reescritura de .NET de código abierto y multiplataforma (2016–2019). Desde la versión 5 se llama solo .NET.', ruta: `${H}/net-core` },
  { t: 'Mono', def: 'Implementación libre de .NET nacida en 2004. Llevó C# a Linux, a los móviles (Xamarin) y a los juegos (Unity), y hoy corre .NET en WebAssembly.', ruta: `${H}/mono-xamarin-y-unity` },
  { t: 'LTS', en: 'Long Term Support', def: 'Versión de .NET con 3 años de soporte. Salen en noviembre de los años impares (.NET 8, .NET 10…).', ruta: `${H}/un-solo-net` },
  { t: 'STS', en: 'Standard Term Support', def: 'Versión de .NET con 2 años de soporte. Salen en noviembre de los años pares (.NET 9, .NET 11…).', ruta: `${H}/un-solo-net` },
];
