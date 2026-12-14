// Los 20 proyectos (decididos el 2026-12-13, ver docs/decisiones.md · Proyectos), en orden.
//
// Los del navegador se resuelven en el sitio: varios archivos, guía por pasos y pruebas ocultas que
// corre el motor. Los descargables son un .zip con una solución (src + tests de xUnit) para resolver
// con el SDK y `dotnet test`.
//
// Un proyecto publicado tiene su guía en src/content/proyectos/<slug>.mdx y sus archivos en
// src/proyectos/<slug>/ (ver herramientas/proyectos.mjs). Los demás se muestran como «Próximamente».

export type Nivel = 'facil' | 'intermedio' | 'avanzado' | 'final';
export type Tipo = 'navegador' | 'descargable';
/** Diseño de la página del proyecto (elegidos el 2026-12-13 entre 10 maquetas por tipo).
 *  Navegador: taller (guía | editor, pruebas debajo), banco (chips de pasos | editor | LEDs de pruebas),
 *  escena (dibujo del programa que reacciona a las pruebas, editor debajo), ficha (plano azul con la tabla
 *  de casos | editor), mision (tarjeta de misión con checks y barra de avance | editor).
 *  Descargable: ficha-descarga, terminal, explorador, escena, caratula, tablero. */
export type Diseno =
  | 'taller' | 'banco' | 'escena' | 'ficha' | 'mision'
  | 'ficha-descarga' | 'terminal' | 'explorador' | 'caratula' | 'tablero';

export interface Proyecto {
  numero: number;
  slug: string;
  titulo: string;
  /** Una o dos líneas, para la tarjeta */
  resumen: string;
  nivel: Nivel;
  tipo: Tipo;
  /** Sección desde la que ya se puede hacer: su reto lo enlaza */
  desde: { linea: 'lenguaje' | 'por-dentro'; seccion: string };
  /** Lo que practica, para las etiquetas de la tarjeta (hasta tres) */
  temas: string[];
  /** Tiempo aproximado */
  horas: string;
  diseno: Diseno;
  publicado?: boolean;
}

export const NIVELES: Record<Nivel, { nombre: string; plural: string }> = {
  facil: { nombre: 'Fácil', plural: 'Fáciles' },
  intermedio: { nombre: 'Intermedio', plural: 'Intermedios' },
  avanzado: { nombre: 'Avanzado', plural: 'Avanzados' },
  final: { nombre: 'Proyecto final', plural: 'Proyectos finales' },
};

export const TIPOS: Record<Tipo, string> = {
  navegador: 'En el navegador',
  descargable: 'Descargable · dotnet test',
};

const L = (seccion: string) => ({ linea: 'lenguaje' as const, seccion });
const D = (seccion: string) => ({ linea: 'por-dentro' as const, seccion });

export const PROYECTOS: Proyecto[] = [
  { numero: 1, slug: 'adivina-el-numero', titulo: 'Adivina el número', resumen: 'El clásico juego de pistas «más alto, más bajo», con intentos limitados y partidas que se pueden repetir.', nivel: 'facil', tipo: 'navegador', desde: L('control-de-flujo'), temas: ['bucles', 'if', 'Random'], horas: '1 h', diseno: 'taller', publicado: true },
  { numero: 2, slug: 'dividir-la-cuenta', titulo: 'Dividir la cuenta', resumen: 'Reparte una cuenta de restaurante con propina entre amigos sin que se pierda ni un centavo.', nivel: 'facil', tipo: 'navegador', desde: L('metodos'), temas: ['decimal', 'métodos', 'tuplas'], horas: '1 h', diseno: 'taller', publicado: true },
  { numero: 3, slug: 'boletin-de-notas', titulo: 'Boletín de notas', resumen: 'Promedios, la mejor nota y quién aprobó en cada materia de un curso.', nivel: 'facil', tipo: 'navegador', desde: L('colecciones'), temas: ['List', 'Dictionary', 'promedios'], horas: '1,5 h', diseno: 'banco', publicado: true },
  { numero: 4, slug: 'validador-de-contrasenas', titulo: 'Validador de contraseñas', resumen: 'Reglas de seguridad que se combinan y explican por qué una contraseña no sirve.', nivel: 'facil', tipo: 'navegador', desde: L('errores-y-excepciones'), temas: ['reglas', 'excepciones', 'resultados'], horas: '1,5 h', diseno: 'banco', publicado: true },
  { numero: 5, slug: 'agenda-de-contactos', titulo: 'Agenda de contactos', resumen: 'Agregar, buscar y ordenar contactos, con datos obligatorios y validaciones.', nivel: 'facil', tipo: 'navegador', desde: L('clases-y-objetos'), temas: ['clases', 'propiedades', 'required'], horas: '2 h', diseno: 'banco', publicado: true },
  { numero: 6, slug: 'figuras-y-areas', titulo: 'Figuras y áreas', resumen: 'Círculos, rectángulos y triángulos que saben calcular su área y su perímetro.', nivel: 'intermedio', tipo: 'navegador', desde: L('herencia-e-interfaces'), temas: ['abstractas', 'interfaces', 'polimorfismo'], horas: '2 h', diseno: 'escena', publicado: true },
  { numero: 7, slug: 'inventario-de-tienda', titulo: 'Inventario de tienda', resumen: 'Productos, existencias y movimientos sin copias inesperadas ni nulls sorpresa.', nivel: 'intermedio', tipo: 'navegador', desde: L('valor-y-referencia'), temas: ['records', 'structs', 'igualdad'], horas: '2 h', diseno: 'ficha', publicado: true },
  { numero: 8, slug: 'maquina-expendedora', titulo: 'Máquina expendedora', resumen: 'Una máquina de estados: monedas, selección, vuelto y lo que no se puede hacer en cada momento.', nivel: 'intermedio', tipo: 'navegador', desde: L('pattern-matching'), temas: ['switch', 'patrones', 'estados'], horas: '2 h', diseno: 'escena', publicado: true },
  { numero: 9, slug: 'calculadora-de-expresiones', titulo: 'Calculadora de expresiones', resumen: 'Lee «2 + 3 * (4 - 1)», lo parte en tokens y lo evalúa respetando la precedencia.', nivel: 'intermedio', tipo: 'navegador', desde: L('uniones'), temas: ['union', 'tokens', 'recursión'], horas: '3 h', diseno: 'mision', publicado: true },
  { numero: 10, slug: 'cola-de-prioridad', titulo: 'Cola de prioridad genérica', resumen: 'Tu propia ColaDePrioridad<T>: un montículo que sirve para cualquier tipo comparable.', nivel: 'intermedio', tipo: 'navegador', desde: L('genericos'), temas: ['genéricos', 'restricciones', 'montículo'], horas: '2,5 h', diseno: 'escena', publicado: true },
  { numero: 11, slug: 'sistema-de-alertas', titulo: 'Sistema de alertas', resumen: 'Sensores que publican eventos y suscriptores que reaccionan, se filtran y se dan de baja.', nivel: 'intermedio', tipo: 'navegador', desde: L('delegados-lambdas-y-eventos'), temas: ['eventos', 'delegados', 'closures'], horas: '2 h', diseno: 'escena', publicado: true },
  { numero: 12, slug: 'analisis-de-ventas', titulo: 'Análisis de ventas', resumen: 'Un año de ventas: totales por mes, mejores clientes y productos que nadie compra.', nivel: 'intermedio', tipo: 'navegador', desde: L('iteradores-y-linq'), temas: ['LINQ', 'agrupar', 'unir'], horas: '2,5 h', diseno: 'ficha', publicado: true },
  { numero: 13, slug: 'conversor-csv-a-json', titulo: 'Conversor de CSV a JSON', resumen: 'Una herramienta de consola que lee un CSV, valida cada fila y escribe un JSON limpio.', nivel: 'avanzado', tipo: 'descargable', desde: L('recursos'), temas: ['streams', 'JSON', 'cultura'], horas: '3 h', diseno: 'explorador', publicado: true },
  { numero: 14, slug: 'descargador-concurrente', titulo: 'Descargador concurrente', resumen: 'Baja muchas páginas a la vez, con límite, reintentos, tiempo máximo y cancelación.', nivel: 'avanzado', tipo: 'descargable', desde: L('asincronia'), temas: ['HttpClient', 'WhenAll', 'cancelación'], horas: '3 h', diseno: 'escena', publicado: true },
  { numero: 15, slug: 'cola-de-trabajos', titulo: 'Cola de trabajos', resumen: 'Productores y consumidores en hilos reales, sin perder ni repetir ningún trabajo.', nivel: 'avanzado', tipo: 'descargable', desde: L('concurrencia-y-paralelismo'), temas: ['Channel', 'hilos', 'Interlocked'], horas: '3 h', diseno: 'caratula', publicado: true },
  { numero: 16, slug: 'lector-de-logs', titulo: 'Lector de logs sin asignaciones', resumen: 'Procesa millones de líneas de log sin crear un solo string de más, y lo demuestra midiendo.', nivel: 'avanzado', tipo: 'descargable', desde: L('alto-rendimiento'), temas: ['Span', 'ArrayPool', 'BenchmarkDotNet'], horas: '3 h', diseno: 'caratula', publicado: true },
  { numero: 17, slug: 'analizador-de-roslyn', titulo: 'Tu propio analizador de Roslyn', resumen: 'Una regla que subraya un error en el editor y lo arregla con un clic.', nivel: 'avanzado', tipo: 'descargable', desde: L('metaprogramacion'), temas: ['Roslyn', 'analizadores', 'code fix'], horas: '3 h', diseno: 'terminal', publicado: true },
  { numero: 18, slug: 'detective-de-memoria', titulo: 'Detective de memoria', resumen: 'Una aplicación que pierde memoria: encuentra la fuga con dotnet-counters y arréglala.', nivel: 'avanzado', tipo: 'descargable', desde: D('memoria-y-gc'), temas: ['GC', 'dotnet-counters', 'fugas'], horas: '2,5 h', diseno: 'escena', publicado: true },
  { numero: 19, slug: 'gestor-de-tareas', titulo: 'Gestor de tareas de consola', resumen: 'Todo el lenguaje junto: comandos, uniones, LINQ, persistencia en JSON, async y pruebas.', nivel: 'final', tipo: 'descargable', desde: L('escribir-buen-csharp'), temas: ['todo el lenguaje', 'JSON', 'xUnit'], horas: '6 h', diseno: 'ficha-descarga', publicado: true },
  { numero: 20, slug: 'inspector-de-ensamblados', titulo: 'Inspector de ensamblados', resumen: 'Lee los metadatos y el IL de tu propio .dll, y compara Debug, Release y Native AOT.', nivel: 'final', tipo: 'descargable', desde: D('jit-y-aot'), temas: ['metadatos', 'IL', 'AOT'], horas: '6 h', diseno: 'tablero', publicado: true },
];

export const proyecto = (slug: string) => PROYECTOS.find((p) => p.slug === slug);
export const rutaProyecto = (slug: string) => `/proyectos/${slug}`;
/** Proyectos que se enlazan desde el reto de esta sección */
export const proyectosDesde = (linea: string, seccion: string) =>
  PROYECTOS.filter((p) => p.desde.linea === linea && p.desde.seccion === seccion);
