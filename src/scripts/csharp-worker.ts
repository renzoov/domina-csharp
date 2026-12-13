/// <reference lib="webworker" />
// Web Worker que carga el runtime de .NET con Roslyn (public/compilador/) y
// compila y ejecuta el código C# que le manda la página.
//
// Va en un worker para que un bucle infinito no congele la página: si se
// pasa del tiempo, la página termina el worker y crea otro.

export type MensajeAlWorker =
  | { tipo: 'ejecutar'; id: number; codigo: string; entrada?: string }
  | { tipo: 'diagnosticar'; id: number; codigo: string }
  | { tipo: 'rayos'; id: number; codigo: string }
  | { tipo: 'completar'; id: number; codigo: string; posicion: number; inicial: string }
  // Proyectos de varios archivos
  | { tipo: 'ejecutarArchivos'; id: number; archivos: ArchivoFuente[]; entrada?: string }
  | { tipo: 'diagnosticarArchivos'; id: number; archivos: ArchivoFuente[] }
  | { tipo: 'completarArchivos'; id: number; archivos: ArchivoFuente[]; archivo: string; posicion: number; inicial: string }
  | { tipo: 'probar'; id: number; archivos: ArchivoFuente[] };

/** Un archivo de un proyecto: nombre (Program.cs, Juego.cs…) y código. */
export interface ArchivoFuente { nombre: string; codigo: string }

export type MensajeDelWorker =
  | { tipo: 'progreso'; cargados: number; total: number }
  | { tipo: 'listo'; msArranque: number; bytes: number; bytesSinComprimir: number }
  | { tipo: 'resultado'; id: number; resultado: Resultado | ResultadoRayos | ResultadoCompletar | ResultadoPruebas }
  | { tipo: 'error'; mensaje: string };

export interface Diagnostico {
  id: string;
  severidad: 'Error' | 'Warning';
  mensaje: string;
  linea: number;
  columna: number;
  lineaFin: number;
  columnaFin: number;
  /** En qué archivo (en los proyectos de varios archivos) */
  archivo?: string;
}

/** Una prueba de un proyecto: de qué paso es, qué comprueba y, si falló, por qué. */
export interface ResultadoPrueba { paso: string; nombre: string; ok: boolean; mensaje: string | null }

export interface ResultadoPruebas {
  compilo: boolean;
  diagnosticos: Diagnostico[];
  pruebas: ResultadoPrueba[];
  /** Si las pruebas no llegaron a terminar */
  excepcion: string | null;
}

export interface Resultado {
  compilo: boolean;
  diagnosticos: Diagnostico[];
  salida: string;
  excepcion: string | null;
  msCompilacion: number;
  msEjecucion: number;
  /** Solo en proyectos: el programa pidió otra línea y la caja de la consola no tenía más */
  entradaAgotada?: boolean;
}

/** Un nodo o token del árbol de sintaxis (claves cortas para que el JSON pese poco). */
export interface NodoSintaxis {
  /** SyntaxKind */
  k: string;
  /** Texto (solo los tokens) */
  t?: string;
  l: number; c: number; lf: number; cf: number;
  /** Hijos */
  h?: NodoSintaxis[];
}

export interface ResultadoRayos {
  compilo: boolean;
  diagnosticos: Diagnostico[];
  arbol?: NodoSintaxis;
  arbolRecortado: boolean;
  il?: string;
}

/** Una sugerencia del autocompletado (claves cortas: pueden ser cientos). */
export interface Sugerencia {
  /** Nombre */
  n: string;
  /** Tipo, con los nombres de iconos de CodeMirror: class, method, property, keyword… */
  t: string;
  /** Detalle: la firma o el tipo */
  d?: string;
  /** Sobrecargas además de la que se muestra */
  s?: number;
}

export interface ResultadoCompletar {
  /** Son miembros de «expr.»: no vienen filtrados por la letra inicial. */
  miembros?: boolean;
  elementos: Sugerencia[];
}

type Exportaciones = {
  Compilador: {
    AgregarReferencia(imagen: Uint8Array): void;
    Ejecutar(codigo: string, entrada: string): Promise<string>;
    Diagnosticar(codigo: string): string;
    Rayos(codigo: string): string;
    Completar(codigo: string, posicion: number, inicial: string): string;
    EjecutarArchivos(archivos: string, entrada: string): Promise<string>;
    DiagnosticarArchivos(archivos: string): string;
    CompletarArchivos(archivos: string, archivo: string, posicion: number, inicial: string): string;
    Probar(archivos: string): Promise<string>;
  };
};

const base = new URL(`${import.meta.env.BASE_URL}compilador/`, self.location.origin);
const enviar = (m: MensajeDelWorker) => self.postMessage(m);

const listo: Promise<Exportaciones> = (async () => {
  const t0 = performance.now();
  // URL calculada en tiempo de ejecución: Vite no debe empaquetar dotnet.js.
  const urlDotnet = new URL('_framework/dotnet.js', base).href;
  const { dotnet } = await import(/* @vite-ignore */ urlDotnet);

  const runtime = await dotnet
    .withApplicationCulture('es-MX')
    // Carga los recursos en español de Roslyn (mensajes de error del compilador).
    .withConfig({ loadAllSatelliteResources: true })
    .withModuleConfig({
      onDownloadResourceProgress: (cargados: number, total: number) =>
        enviar({ tipo: 'progreso', cargados, total }),
    })
    .create();

  const exp: Exportaciones = await runtime.getAssemblyExports(runtime.getConfig().mainAssemblyName);

  // Ensamblados de referencia: contra ellos compila Roslyn el código del alumno. Vienen en un solo
  // paquete comprimido con gzip (herramientas/compilador.mjs), uno detrás de otro.
  const indice: { paquete: string; refs: { nombre: string; bytes: number }[] } = await (await fetch(new URL('refs.json', base))).json();
  const crudo = new Uint8Array(await (await fetch(new URL(indice.paquete, base))).arrayBuffer());
  // Si algún servidor ya lo descomprimió por el camino, no empieza con la firma de gzip (1f 8b).
  const datos = crudo[0] === 0x1f && crudo[1] === 0x8b
    ? new Uint8Array(await new Response(new Blob([crudo]).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer())
    : crudo;
  let pos = 0;
  for (const r of indice.refs) {
    exp.Compilador.AgregarReferencia(datos.slice(pos, pos + r.bytes));
    pos += r.bytes;
  }

  // Lo que bajó por la red (transferSize, 0 si vino de caché) y su tamaño real.
  const recursos = performance.getEntriesByType('resource') as PerformanceResourceTiming[];
  const bytes = recursos.reduce((s, r) => s + r.transferSize, 0);
  const bytesSinComprimir = recursos.reduce((s, r) => s + r.decodedBodySize, 0);
  enviar({ tipo: 'listo', msArranque: Math.round(performance.now() - t0), bytes, bytesSinComprimir });
  return exp;
})();

listo.catch((e) => enviar({ tipo: 'error', mensaje: String(e?.stack ?? e) }));

// La primera sugerencia tarda unos segundos: el intérprete de WebAssembly pasa por primera vez por
// el código de Roslyn que busca miembros y métodos de extensión. Se hace una de práctica en cuanto
// el worker queda libre, para que la del alumno salga rápida.
let ultimoPedido = 0;
let calentado = false;
listo.then((exp) => {
  const intentar = () => {
    if (calentado) return;
    if (performance.now() - ultimoPedido < 1500) { setTimeout(intentar, 1000); return; }
    calentado = true;
    const codigo = 'var l = new List<int>();\nl.';
    try { exp.Compilador.Completar(codigo, codigo.length, ''); } catch { /* solo era práctica */ }
  };
  setTimeout(intentar, 1500);
}, () => {});

self.addEventListener('message', async (ev: MessageEvent<MensajeAlWorker>) => {
  const m = ev.data;
  ultimoPedido = performance.now();
  try {
    const exp = await listo;
    const C = exp.Compilador;
    const json = m.tipo === 'diagnosticar' ? C.Diagnosticar(m.codigo)
      : m.tipo === 'rayos' ? C.Rayos(m.codigo)
      : m.tipo === 'completar' ? C.Completar(m.codigo, m.posicion, m.inicial)
      : m.tipo === 'ejecutarArchivos' ? await C.EjecutarArchivos(JSON.stringify(m.archivos), m.entrada ?? '')
      : m.tipo === 'diagnosticarArchivos' ? C.DiagnosticarArchivos(JSON.stringify(m.archivos))
      : m.tipo === 'completarArchivos' ? C.CompletarArchivos(JSON.stringify(m.archivos), m.archivo, m.posicion, m.inicial)
      : m.tipo === 'probar' ? await C.Probar(JSON.stringify(m.archivos))
      : await C.Ejecutar(m.codigo, m.entrada ?? '');
    enviar({ tipo: 'resultado', id: m.id, resultado: JSON.parse(json) });
  } catch (e: any) {
    enviar({ tipo: 'error', mensaje: String(e?.stack ?? e) });
  }
});
