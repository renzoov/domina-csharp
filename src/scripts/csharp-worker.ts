/// <reference lib="webworker" />
// Web Worker que carga el runtime de .NET con Roslyn (public/compilador/) y
// compila y ejecuta el código C# que le manda la página.
//
// Va en un worker para que un bucle infinito no congele la página: si se
// pasa del tiempo, la página termina el worker y crea otro.

export type MensajeAlWorker =
  | { tipo: 'ejecutar'; id: number; codigo: string; entrada?: string }
  | { tipo: 'diagnosticar'; id: number; codigo: string }
  | { tipo: 'rayos'; id: number; codigo: string };

export type MensajeDelWorker =
  | { tipo: 'progreso'; cargados: number; total: number }
  | { tipo: 'listo'; msArranque: number; bytes: number; bytesSinComprimir: number }
  | { tipo: 'resultado'; id: number; resultado: Resultado | ResultadoRayos }
  | { tipo: 'error'; mensaje: string };

export interface Diagnostico {
  id: string;
  severidad: 'Error' | 'Warning';
  mensaje: string;
  linea: number;
  columna: number;
  lineaFin: number;
  columnaFin: number;
}

export interface Resultado {
  compilo: boolean;
  diagnosticos: Diagnostico[];
  salida: string;
  excepcion: string | null;
  msCompilacion: number;
  msEjecucion: number;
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

type Exportaciones = {
  Compilador: {
    AgregarReferencia(imagen: Uint8Array): void;
    Ejecutar(codigo: string, entrada: string): Promise<string>;
    Diagnosticar(codigo: string): string;
    Rayos(codigo: string): string;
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

  // Ensamblados de referencia: contra ellos compila Roslyn el código del alumno.
  const nombres: string[] = await (await fetch(new URL('refs.json', base))).json();
  const imagenes = await Promise.all(
    nombres.map(async (n) => new Uint8Array(await (await fetch(new URL(`refs/${n}.bin`, base))).arrayBuffer())),
  );
  for (const img of imagenes) exp.Compilador.AgregarReferencia(img);

  // Lo que bajó por la red (transferSize, 0 si vino de caché) y su tamaño real.
  const recursos = performance.getEntriesByType('resource') as PerformanceResourceTiming[];
  const bytes = recursos.reduce((s, r) => s + r.transferSize, 0);
  const bytesSinComprimir = recursos.reduce((s, r) => s + r.decodedBodySize, 0);
  enviar({ tipo: 'listo', msArranque: Math.round(performance.now() - t0), bytes, bytesSinComprimir });
  return exp;
})();

listo.catch((e) => enviar({ tipo: 'error', mensaje: String(e?.stack ?? e) }));

self.addEventListener('message', async (ev: MessageEvent<MensajeAlWorker>) => {
  const m = ev.data;
  try {
    const exp = await listo;
    const json = m.tipo === 'diagnosticar' ? exp.Compilador.Diagnosticar(m.codigo)
      : m.tipo === 'rayos' ? exp.Compilador.Rayos(m.codigo)
      : await exp.Compilador.Ejecutar(m.codigo, m.entrada ?? '');
    enviar({ tipo: 'resultado', id: m.id, resultado: JSON.parse(json) });
  } catch (e: any) {
    enviar({ tipo: 'error', mensaje: String(e?.stack ?? e) });
  }
});
