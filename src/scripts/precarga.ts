// Precarga del motor de C#: baja sus archivos a la caché HTTP en segundo plano, para que «Editar y
// ejecutar» arranque sin esperar la descarga. No arranca el runtime (eso gastaría CPU y memoria):
// solo calienta la caché. El runtime pide cada archivo con cache: 'force-cache', así que después
// los toma de ahí sin volver a la red.
//
// Solo corre si la conexión es buena, sin ahorro de datos, con la página ya cargada y el navegador
// ocioso, y se detiene si el motor arranca de verdad mientras tanto.

const BASE = `${import.meta.env.BASE_URL}compilador/`;
const CLAVE = 'domina-csharp:motor-precargado';
const EN_PARALELO = 3;

let detenido = false;

/** Lo llama el motor al arrancar: desde ahí, las descargas las hace el runtime. */
export function detenerPrecarga() {
  detenido = true;
}

type Recurso = { name: string; virtualPath?: string };

function conexionBuena(): boolean {
  const c = (navigator as any).connection;
  if (!c) return true; // Firefox y Safari no informan la conexión
  if (c.saveData) return false;
  return !['slow-2g', '2g', '3g'].includes(c.effectiveType);
}

/** Lee del dotnet.js la lista de archivos que el runtime va a pedir al arrancar. */
async function listaDelRuntime(): Promise<{ urls: string[]; version: string }> {
  const texto = await (await fetch(`${BASE}_framework/dotnet.js`, { cache: 'force-cache' })).text();
  const i = texto.indexOf('/*json-start*/');
  const j = texto.indexOf('/*json-end*/');
  if (i < 0 || j < 0) throw new Error('dotnet.js sin configuración de arranque');
  const r = JSON.parse(texto.slice(i + '/*json-start*/'.length, j)).resources;

  const fw = (n: string) => `${BASE}_framework/${n}`;
  const nombres: string[] = [];
  for (const clave of ['jsModuleNative', 'jsModuleRuntime', 'wasmNative', 'coreAssembly', 'assembly']) {
    for (const x of (r[clave] ?? []) as Recurso[]) nombres.push(fw(x.name));
  }
  // ICU por fragmentos: el runtime pide siempre el que no trae chino, japonés ni coreano (medido con
  // es-MX, en-US y ja-JP). El más chico, EFIGS, no alcanza: una lección usa la cultura tr-TR.
  for (const x of (r.icu ?? []) as Recurso[]) if (x.virtualPath === 'icudt_no_CJK.dat') nombres.push(fw(x.name));
  // Recursos en español de Roslyn (los mensajes del compilador).
  for (const [cultura, lista] of Object.entries(r.satelliteResources ?? {}) as [string, Recurso[]][]) {
    for (const x of lista) nombres.push(fw(`${cultura}/${x.name}`));
  }
  // Ensamblados de referencia contra los que compila Roslyn.
  const indice: { paquete: string } = await (await fetch(`${BASE}refs.json`)).json();
  nombres.push(`${BASE}${indice.paquete}`);

  const version = (r.wasmNative?.[0]?.name as string | undefined) ?? 'x';
  return { urls: nombres, version };
}

async function bajar(urls: string[]) {
  let siguiente = 0;
  const trabajador = async () => {
    while (!detenido && siguiente < urls.length) {
      const url = urls[siguiente++];
      try {
        // Se lee el cuerpo entero: si no, el navegador puede no guardar la respuesta en caché.
        const resp = await fetch(url, { cache: 'force-cache', priority: 'low' } as RequestInit);
        await resp.arrayBuffer();
      } catch { /* sin red: se reintentará cuando el motor arranque */ }
    }
  };
  await Promise.all(Array.from({ length: EN_PARALELO }, trabajador));
}

/** Programa la precarga si la página usa el motor y las condiciones lo permiten. */
export function programarPrecarga() {
  if (!conexionBuena()) return;
  if (sessionStorage.getItem(CLAVE)) return;

  const empezar = async () => {
    if (detenido || !conexionBuena()) return;
    try {
      const { urls, version } = await listaDelRuntime();
      // En una visita anterior ya quedó todo en caché (y el motor no cambió): nada que hacer.
      if (localStorage.getItem(CLAVE) === version) { sessionStorage.setItem(CLAVE, '1'); return; }
      await bajar(urls);
      if (!detenido) {
        localStorage.setItem(CLAVE, version);
        sessionStorage.setItem(CLAVE, '1');
      }
    } catch { /* la precarga es opcional: si falla, el motor se descarga al usarlo */ }
  };

  const cuandoOcioso = () => {
    // Unos segundos de margen: primero la página, sus imágenes y las fuentes.
    setTimeout(() => {
      if ('requestIdleCallback' in window) requestIdleCallback(() => void empezar(), { timeout: 5000 });
      else void empezar();
    }, 2500);
  };
  if (document.readyState === 'complete') cuandoOcioso();
  else addEventListener('load', cuandoOcioso, { once: true });
}
