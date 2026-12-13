// Editor de C# del sitio: CodeMirror 6 + el motor de C# (Roslyn y .NET en WebAssembly, en un worker).
// Se descarga solo cuando hace falta (al pulsar «Editar y ejecutar» o abrir un Laboratorio).
//
// - Mientras escribes, Roslyn compila (sin ejecutar) y subraya los errores con su mensaje en español.
// - Autocompletado con Roslyn: al escribir un nombre o un punto (o con Ctrl+Espacio) sugiere lo que
//   existe en ese punto del código, con su firma.
// - Ctrl+Enter (o el botón) compila y ejecuta; la salida aparece debajo.
import { basicSetup, EditorView } from 'codemirror';
import { keymap } from '@codemirror/view';
import { EditorState, Prec } from '@codemirror/state';
import { HighlightStyle, StreamLanguage, syntaxHighlighting, indentUnit } from '@codemirror/language';
import { csharp } from '@codemirror/legacy-modes/mode/clike';
import { forceLinting, linter, lintGutter, type Diagnostic as Marca } from '@codemirror/lint';
import { tags as t } from '@lezer/highlight';
import { indentWithTab } from '@codemirror/commands';
import { autocompletion, type Completion, type CompletionContext, type CompletionResult } from '@codemirror/autocomplete';
import { MotorCSharp, TiempoAgotado, type ArchivoFuente, type Resultado, type ResultadoCompletar } from './csharp';

// ---------- El motor: uno solo por página ----------

let motor: MotorCSharp | null = null;
let listo = false;
const oyentes = new Set<(cargados: number, total: number) => void>();
const alListo = new Set<() => void>();

export function obtenerMotor(): MotorCSharp {
  if (!motor) {
    motor = new MotorCSharp({
      onProgreso: (c, tot) => oyentes.forEach((f) => f(c, tot)),
      onListo: () => { listo = true; alListo.forEach((f) => f()); },
    });
  }
  return motor;
}
export const motorListo = () => listo;

// ---------- Colores: los mismos del resto del sitio ----------

const resaltado = HighlightStyle.define([
  { tag: [t.keyword, t.modifier, t.controlKeyword, t.operatorKeyword, t.typeName, t.bool, t.null, t.atom], color: 'var(--k)' },
  { tag: [t.string, t.special(t.string), t.character], color: 'var(--s)' },
  { tag: [t.number], color: 'var(--n)' },
  { tag: [t.comment, t.lineComment, t.blockComment], color: 'var(--c)', fontStyle: 'italic' },
  { tag: [t.className, t.definition(t.typeName)], color: 'var(--t)' },
  { tag: [t.function(t.variableName), t.function(t.propertyName)], color: 'var(--m)' },
  { tag: [t.meta], color: 'var(--l3)' },
]);

// ---------- Autocompletado ----------

// Letras de cualquier idioma: en los ejemplos hay nombres como «año» o «Canción».
const letra = /[\p{L}\p{N}_]/u;
const prioridad: Record<string, number> = { variable: 3, function: 2, property: 1, method: 1, constant: 1, keyword: -1 };

type PedirSugerencias = (texto: string, posicion: number, inicial: string) => Promise<ResultadoCompletar>;
const sugerenciasDeUnArchivo: PedirSugerencias = (texto, posicion, inicial) => obtenerMotor().completar(texto, posicion, inicial);

const completarCon = (pedir: PedirSugerencias) => (ctx: CompletionContext) => completarCSharp(ctx, pedir);

async function completarCSharp(ctx: CompletionContext, pedir: PedirSugerencias): Promise<CompletionResult | null> {
  if (!listo) return null;
  const palabra = ctx.matchBefore(/[\p{L}\p{N}_]*$/u)!;
  const trasPunto = ctx.state.sliceDoc(palabra.from - 1, palabra.from) === '.';
  if (/^\p{N}/u.test(palabra.text)) return null; // un número, no un nombre
  if (!trasPunto && !ctx.explicit && palabra.text.length === 0) return null;
  // Sin «expr.» delante, el motor filtra por la primera letra para no mandar miles de nombres.
  const inicial = trasPunto ? '' : palabra.text.slice(0, 1);
  const texto = ctx.state.doc.toString();

  let r;
  try { r = await pedir(texto, palabra.from, inicial); } catch { return null; }
  if (ctx.aborted || r.elementos.length === 0) return null;

  const opciones = r.elementos.map((e): Completion => ({
    label: e.n,
    type: e.t,
    detail: e.s ? `${e.d ?? ''}  (+${e.s} ${e.s === 1 ? 'sobrecarga' : 'sobrecargas'})` : e.d,
    boost: prioridad[e.t] ?? 0,
  }));
  const minuscula = inicial.toLowerCase();
  return {
    from: palabra.from,
    options: opciones,
    // Mientras se siga escribiendo la misma palabra, CodeMirror filtra esta lista sin volver a preguntar.
    validFor: (t) => [...t].every((c) => letra.test(c)) && (!inicial || t.slice(0, 1).toLowerCase() === minuscula),
  };
}

// La lista de sugerencias con la paleta del sitio.
const temaSugerencias = EditorView.theme({
  '.cm-tooltip.cm-tooltip-autocomplete': { borderRadius: 'var(--radio-chico)', overflow: 'hidden', boxShadow: '0 6px 20px rgb(0 0 0 / .18)' },
  '.cm-tooltip.cm-tooltip-autocomplete > ul': { fontFamily: 'var(--mono)', fontSize: '.85em', maxHeight: '14em' },
  '.cm-tooltip-autocomplete ul li[aria-selected]': { background: 'var(--acento)', color: 'var(--sobre-acento)' },
  '.cm-completionLabel': { color: 'var(--texto)' },
  'li[aria-selected] .cm-completionLabel, li[aria-selected] .cm-completionDetail': { color: 'inherit' },
  '.cm-completionMatchedText': { textDecoration: 'none', fontWeight: '700', color: 'var(--acento)' },
  'li[aria-selected] .cm-completionMatchedText': { color: 'inherit' },
  '.cm-completionDetail': { color: 'var(--texto-3)', fontStyle: 'normal', marginLeft: '.8em' },
  '.cm-completionIcon': { opacity: '.75' },
});

// ---------- Crear un editor ----------

export interface Editor { vista: EditorView; codigo(): string; poner(codigo: string): void }

type PedirDiagnosticos = (texto: string) => Promise<Resultado['diagnosticos']>;

function extensiones(diagnosticos: PedirDiagnosticos, sugerencias: PedirSugerencias, ejecutar: () => void, ajustar: boolean, soloLectura = false) {
  const diagnosticar = linter(async (vista) => {
    if (!listo) return [];
    const texto = vista.state.doc.toString();
    let ds: Resultado['diagnosticos'];
    try { ds = await diagnosticos(texto); } catch { return []; }
    if (vista.state.doc.toString() !== texto) return [];
    return ds.map((d): Marca => {
      const doc = vista.state.doc;
      const linea = doc.line(Math.min(Math.max(d.linea, 1), doc.lines));
      const desde = Math.min(linea.from + d.columna - 1, linea.to);
      const lineaFin = doc.line(Math.min(Math.max(d.lineaFin, 1), doc.lines));
      let hasta = Math.min(lineaFin.from + d.columnaFin - 1, lineaFin.to);
      if (hasta <= desde) hasta = Math.min(desde + 1, doc.length);
      return { from: desde, to: hasta, severity: d.severidad === 'Error' ? 'error' : 'warning', message: `${d.id}: ${d.mensaje}` };
    });
  }, { delay: 450 });

  return [
        basicSetup,
        StreamLanguage.define(csharp),
        // «override»: solo Roslyn; el modo clike trae su propia lista de palabras clave, sin contexto.
        autocompletion({ override: [completarCon(sugerencias)] }),
        temaSugerencias,
        syntaxHighlighting(resaltado),
        indentUnit.of('    '),
        EditorState.tabSize.of(4),
        keymap.of([indentWithTab]),
        Prec.highest(keymap.of([{ key: 'Mod-Enter', run: () => { ejecutar(); return true; } }])),
        lintGutter(),
        ...(ajustar ? [EditorView.lineWrapping] : []),
        diagnosticar,
        EditorView.contentAttributes.of({ 'aria-label': 'Editor de código C#', spellcheck: 'false', autocorrect: 'off', autocapitalize: 'off' }),
        ...(soloLectura ? [EditorState.readOnly.of(true), EditorView.editable.of(false)] : []),
  ];
}

export function crearEditor(caja: HTMLElement, codigo: string, ejecutar: () => void, ajustar = false): Editor {
  const vista = new EditorView({
    parent: caja,
    state: EditorState.create({
      doc: codigo,
      extensions: extensiones(async (t) => (await obtenerMotor().diagnosticar(t)).diagnosticos, sugerenciasDeUnArchivo, ejecutar, ajustar),
    }),
  });
  // Cuando el motor termina de cargar, se revisa el código que ya está escrito.
  alListo.add(() => forceLinting(vista));
  return {
    vista,
    codigo: () => vista.state.doc.toString(),
    poner: (c) => vista.dispatch({ changes: { from: 0, to: vista.state.doc.length, insert: c } }),
  };
}

// ---------- Un editor con varios archivos (proyectos) ----------

export interface ArchivoEditable { nombre: string; codigo: string; soloLectura?: boolean }

export interface EditorArchivos {
  vista: EditorView;
  /** Todos los archivos con su contenido actual */
  archivos(): ArchivoFuente[];
  /** El archivo que se está viendo */
  actual(): string;
  abrir(nombre: string): void;
  poner(nombre: string, codigo: string): void;
  /** Se llama cada vez que cambia el texto de algún archivo */
  alCambiar(f: () => void): void;
}

/** Un solo EditorView que cambia de estado al cambiar de pestaña: cada archivo guarda su propio deshacer. */
export function crearEditorArchivos(caja: HTMLElement, lista: ArchivoEditable[], ejecutar: () => void): EditorArchivos {
  const estados = new Map<string, EditorState>();
  const cambios = new Set<() => void>();
  let actual = lista[0].nombre;
  const contenido = (nombre: string) => (nombre === actual ? vista.state : estados.get(nombre)!).doc.toString();
  const todos = (): ArchivoFuente[] => lista.map((a) => ({ nombre: a.nombre, codigo: contenido(a.nombre) }));
  // Roslyn compila el proyecto entero, pero el editor solo marca los errores del archivo abierto.
  const diagnosticos = (nombre: string): PedirDiagnosticos => async (texto) => {
    const archivos = todos().map((a) => (a.nombre === nombre ? { ...a, codigo: texto } : a));
    return (await obtenerMotor().diagnosticarArchivos(archivos)).diagnosticos.filter((d) => d.archivo === nombre);
  };
  const sugerencias = (nombre: string): PedirSugerencias => async (texto, posicion, inicial) => {
    const archivos = todos().map((a) => (a.nombre === nombre ? { ...a, codigo: texto } : a));
    return obtenerMotor().completarArchivos(archivos, nombre, posicion, inicial);
  };
  const avisar = EditorView.updateListener.of((u) => { if (u.docChanged) cambios.forEach((f) => f()); });
  for (const a of lista)
    estados.set(a.nombre, EditorState.create({
      doc: a.codigo,
      extensions: [...extensiones(diagnosticos(a.nombre), sugerencias(a.nombre), ejecutar, false, a.soloLectura), avisar],
    }));
  const vista = new EditorView({ parent: caja, state: estados.get(actual)! });
  alListo.add(() => forceLinting(vista));
  return {
    vista,
    archivos: todos,
    actual: () => actual,
    abrir(nombre) {
      if (nombre === actual) return;
      estados.set(actual, vista.state);
      actual = nombre;
      vista.setState(estados.get(nombre)!);
      if (listo) forceLinting(vista);
    },
    poner(nombre, codigo) {
      if (nombre === actual) vista.dispatch({ changes: { from: 0, to: vista.state.doc.length, insert: codigo } });
      else {
        const e = estados.get(nombre)!;
        estados.set(nombre, e.update({ changes: { from: 0, to: e.doc.length, insert: codigo } }).state);
        cambios.forEach((f) => f());
      }
    },
    alCambiar: (f) => { cambios.add(f); },
  };
}

// ---------- Mostrar un resultado ----------

const escapar = (s: string) => s.replace(/&/g, '&amp;').replace(/</g, '&lt;');

/** Deja la traza de una excepción en lo que le sirve al alumno: tipo, mensaje y líneas de su código */
export function limpiarTraza(ex: string): string {
  const lineas = ex.replace(/\r\n/g, '\n').split('\n');
  const primera = lineas[0];
  const propias = lineas.filter((l) => /^\s+at /.test(l) && /Program\.cs|<Main>\$|Program\./.test(l) && !/System\.Reflection|RuntimeMethodHandle/.test(l))
    .map((l) => l.replace(/^\s+at /, '   en ').replace(/Program\.<Main>\$\(String\[\] args\)/, 'el programa principal').replace(/ in Program\.cs:line (\d+)/, ' (línea $1)'));
  return [primera, ...propias].join('\n');
}

export function pintarResultado(pre: HTMLElement, r: Resultado) {
  if (!r.compilo) {
    const errores = r.diagnosticos.filter((d) => d.severidad === 'Error');
    pre.innerHTML = errores.map((d) => `<span class="error">${d.archivo && d.archivo !== 'Program.cs' ? escapar(d.archivo) : ''}(${d.linea},${d.columna}): error ${d.id}: ${escapar(d.mensaje)}</span>`).join('\n');
    return;
  }
  let html = escapar(r.salida.replace(/\s+$/, ''));
  if (r.excepcion) html += `${html ? '\n' : ''}<span class="excepcion">Excepción no controlada: ${escapar(limpiarTraza(r.excepcion))}</span>`;
  if (r.entradaAgotada) html += `${html ? '\n' : ''}<span class="aviso">(Pidió otra línea y la caja de la consola no tiene más: el programa se detuvo aquí.)</span>`;
  if (!html) html = '<span class="aviso">(no escribe nada)</span>';
  const avisos = r.diagnosticos.filter((d) => d.severidad !== 'Error').length;
  if (avisos) html += `\n<span class="aviso">${avisos === 1 ? '1 advertencia' : `${avisos} advertencias`} del compilador: pasa el mouse por lo subrayado.</span>`;
  pre.innerHTML = html;
}

/** Ejecuta el código y pinta el resultado. Devuelve el resultado (o null si no se pudo ejecutar). */
export async function correr(codigo: string, entrada: string, pre: HTMLElement, estado: HTMLElement): Promise<Resultado | null> {
  try {
    if (!listo) estado.querySelector('.texto')!.textContent = 'Esperando al motor de C#…';
    const r = await obtenerMotor().ejecutar(codigo, entrada);
    pintarResultado(pre, r);
    estado.querySelector('.texto')!.textContent = r.compilo
      ? `Compilado en ${r.msCompilacion} ms · ejecutado en ${r.msEjecucion} ms`
      : 'No compila: revisa los errores.';
    return r;
  } catch (e) {
    pre.innerHTML = e instanceof TiempoAgotado
      ? `<span class="excepcion">Se detuvo: tardó más de ${e.ms / 1000} s. ¿Un bucle que nunca termina?</span>`
      : `<span class="excepcion">El motor falló: ${escapar(String(e))}</span>`;
    estado.querySelector('.texto')!.textContent = 'El motor se reinició.';
    return null;
  }
}

/** Barra de estado con el progreso de descarga del motor */
export function barraEstado(): HTMLElement {
  const estado = document.createElement('div');
  estado.className = 'estado';
  estado.setAttribute('aria-live', 'polite');
  estado.innerHTML = `<span class="texto"></span><span class="barra" aria-hidden="true"><i></i></span>`;
  const texto = estado.querySelector<HTMLElement>('.texto')!;
  const barra = estado.querySelector<HTMLElement>('.barra')!;
  const relleno = barra.querySelector<HTMLElement>('i')!;
  if (listo) {
    barra.hidden = true;
    texto.textContent = 'Listo. Ctrl+Enter para ejecutar.';
  } else {
    texto.textContent = 'Descargando el motor de C# (unos 8 MB, solo la primera vez)…';
    const prog = (c: number, tot: number) => { relleno.style.width = `${Math.round((c / Math.max(tot, 1)) * 100)}%`; };
    oyentes.add(prog);
    alListo.add(() => { oyentes.delete(prog); barra.hidden = true; texto.textContent = 'Listo. Escribe y pulsa Ctrl+Enter para ejecutar.'; });
  }
  return estado;
}

// ---------- «Editar y ejecutar» de un <Ejemplo> ----------

export function abrirEditor(fig: HTMLElement) {
  const fuente = JSON.parse(fig.querySelector('[data-fuente]')!.textContent!) as { codigo: string; entrada: string };
  const vistaCodigo = fig.querySelector<HTMLElement>('[data-codigo-vista]')!;
  const cajaEditor = fig.querySelector<HTMLElement>('[data-editor]')!;
  const pre = fig.querySelector<HTMLElement>('[data-salida]')!;
  const botonEditar = fig.querySelector<HTMLButtonElement>('[data-editar]')!;
  obtenerMotor();

  const estado = barraEstado();
  let entrada: HTMLTextAreaElement | null = null;
  const ejecutar = async () => {
    botonEjecutar.disabled = true;
    pre.hidden = false;
    await correr(editor.codigo(), entrada?.value ?? '', pre, estado);
    botonEjecutar.disabled = false;
  };
  const editor = crearEditor(cajaEditor, fuente.codigo, () => void ejecutar());
  vistaCodigo.hidden = true;
  cajaEditor.hidden = false;
  cajaEditor.after(estado);

  if (fuente.entrada) {
    const caja = document.createElement('div');
    caja.className = 'entrada-caja';
    const id = `entrada-${fig.dataset.ejemplo!.replace(/\W/g, '-')}`;
    caja.innerHTML = `<label for="${id}">Lo que escribes en la consola (una línea por cada ReadLine)</label><textarea id="${id}" spellcheck="false"></textarea>`;
    entrada = caja.querySelector('textarea')!;
    entrada.value = fuente.entrada.replace(/\s+$/, '');
    estado.after(caja);
  }

  const acciones = document.createElement('div');
  acciones.className = 'acciones';
  const botonEjecutar = document.createElement('button');
  botonEjecutar.type = 'button';
  botonEjecutar.className = 'ejecutar';
  botonEjecutar.textContent = 'Ejecutar ▶';
  botonEjecutar.title = 'Ctrl+Enter';
  botonEjecutar.addEventListener('click', () => void ejecutar());
  const restaurar = document.createElement('button');
  restaurar.type = 'button';
  restaurar.className = 'restaurar';
  restaurar.textContent = 'Volver al original';
  restaurar.addEventListener('click', () => { editor.poner(fuente.codigo); if (entrada) entrada.value = fuente.entrada.replace(/\s+$/, ''); });
  acciones.append(botonEjecutar, restaurar);
  botonEditar.replaceWith(acciones);
  editor.vista.focus();
}
