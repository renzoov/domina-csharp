// Forma de la guía de un proyecto del navegador. Cada proyecto vive en src/proyectos/<slug>/:
//
//   guia.ts          esta guía: los pasos con su consigna y sus pistas
//   inicio/*.cs      los archivos con los que empieza el alumno (en el orden de `archivos`)
//   pruebas/PasoN.cs las pruebas ocultas de cada paso: una clase PasoN con métodos [Prueba("…")]
//   solucion/*.cs    una solución completa (herramientas/proyectos.mjs comprueba que pase todo)
//
// Las pruebas se compilan junto con los archivos del alumno. Para los programas de consola,
// Programa.Correr("50", "25") corre su Program.cs «escribiendo» esas líneas y devuelve la Salida.

export interface ArchivoGuia {
  nombre: string;
  /** Un archivo de apoyo que el alumno no necesita cambiar (se muestra, pero no se edita) */
  soloLectura?: boolean;
}

export interface PasoGuia {
  titulo: string;
  /** Qué tiene que lograr. HTML corto: <code>, <b>, <i> */
  consigna: string;
  /** Pistas de menos a más concretas; se muestran de a una */
  pistas: string[];
}

export interface GuiaProyecto {
  /** Qué se construye, en dos o tres líneas (HTML) */
  intro: string;
  /** Cómo se ve el programa terminado, en la consola */
  ejemplo?: string;
  archivos: ArchivoGuia[];
  /** Lo que aparece escrito en «Lo que escribes en la consola» al empezar */
  entrada?: string;
  pasos: PasoGuia[];
}

// ---------- Descargables ----------
// Un proyecto descargable vive en src/proyectos/<slug>/ (ver herramientas/descargables.mjs):
//
//   descarga.ts      esta guía: las tareas, en orden
//   inicio/**        la solución de .NET tal como se descarga (src/, tests/ con xUnit, README.md)
//   solucion/**      los archivos que cambian en la solución terminada
//   verificado.json  la huella de la última verificación con el SDK
//   Escena.astro     (opcional) el dibujo de los diseños «escena» y «caratula»
//
// Las pruebas de una tarea son los [Fact]/[Theory] con DisplayName de su clase de pruebas.

export interface TareaDescarga {
  titulo: string;
  /** El archivo donde se trabaja, relativo a la solución (src/CsvAJson/LectorCsv.cs) */
  archivo: string;
  /** Qué hay que lograr. HTML corto */
  consigna: string;
  /** La clase de pruebas que la verifica (el nombre del archivo, sin .cs) */
  pruebas: string;
  pistas: string[];
}

export interface GuiaDescarga {
  /** Qué se construye (HTML) */
  intro: string;
  /** Cómo se ve el programa terminado */
  ejemplo?: string;
  /** Lo que hay que tener instalado, además del SDK de .NET 11 */
  requisitos?: string[];
  /** Lo que se aprende, en pocas palabras (para las etiquetas y la carátula) */
  aprender: string[];
  /** Comandos para empezar, además de `dotnet test` */
  comandos?: { comando: string; para: string }[];
  tareas: TareaDescarga[];
}
