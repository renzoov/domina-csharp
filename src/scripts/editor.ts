// Editor de C# del sitio: CodeMirror 6 + el motor de C# (Roslyn y .NET en WebAssembly, en un worker).
// Se descarga solo cuando hace falta (al pulsar «Editar y ejecutar» o abrir un Laboratorio).
//
// - Mientras escribes, Roslyn compila (sin ejecutar) y subraya los errores con su mensaje en español.
// - Ctrl+Enter (o el botón) compila y ejecuta; la salida aparece debajo.
import { basicSetup, EditorView } from 'codemirror';
import { keymap } from '@codemirror/view';
import { EditorState, Prec } from '@codemirror/state';
import { HighlightStyle, StreamLanguage, syntaxHighlighting, indentUnit } from '@codemirror/language';
import { csharp } from '@codemirror/legacy-modes/mode/clike';
import { forceLinting, linter, lintGutter, type Diagnostic as Marca } from '@codemirror/lint';
import { tags as t } from '@lezer/highlight';
import { indentWithTab } from '@codemirror/commands';
import { MotorCSharp, TiempoAgotado, type Resultado } from './csharp';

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

// ---------- Crear un editor ----------

export interface Editor { vista: EditorView; codigo(): string; poner(codigo: string): void }

export function crearEditor(caja: HTMLElement, codigo: string, ejecutar: () => void, ajustar = false): Editor {
  const diagnosticar = linter(async (vista) => {
    if (!listo) return [];
    const texto = vista.state.doc.toString();
    let r: Resultado;
    try { r = await obtenerMotor().diagnosticar(texto); } catch { return []; }
    if (vista.state.doc.toString() !== texto) return [];
    return r.diagnosticos.map((d): Marca => {
      const doc = vista.state.doc;
      const linea = doc.line(Math.min(Math.max(d.linea, 1), doc.lines));
      const desde = Math.min(linea.from + d.columna - 1, linea.to);
      const lineaFin = doc.line(Math.min(Math.max(d.lineaFin, 1), doc.lines));
      let hasta = Math.min(lineaFin.from + d.columnaFin - 1, lineaFin.to);
      if (hasta <= desde) hasta = Math.min(desde + 1, doc.length);
      return { from: desde, to: hasta, severity: d.severidad === 'Error' ? 'error' : 'warning', message: `${d.id}: ${d.mensaje}` };
    });
  }, { delay: 450 });

  const vista = new EditorView({
    parent: caja,
    state: EditorState.create({
      doc: codigo,
      extensions: [
        basicSetup,
        StreamLanguage.define(csharp),
        syntaxHighlighting(resaltado),
        indentUnit.of('    '),
        EditorState.tabSize.of(4),
        keymap.of([indentWithTab]),
        Prec.highest(keymap.of([{ key: 'Mod-Enter', run: () => { ejecutar(); return true; } }])),
        lintGutter(),
        ...(ajustar ? [EditorView.lineWrapping] : []),
        diagnosticar,
        EditorView.contentAttributes.of({ 'aria-label': 'Editor de código C#', spellcheck: 'false', autocorrect: 'off', autocapitalize: 'off' }),
      ],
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
    pre.innerHTML = errores.map((d) => `<span class="error">(${d.linea},${d.columna}): error ${d.id}: ${escapar(d.mensaje)}</span>`).join('\n');
    return;
  }
  let html = escapar(r.salida.replace(/\s+$/, ''));
  if (r.excepcion) html += `${html ? '\n' : ''}<span class="excepcion">Excepción no controlada: ${escapar(limpiarTraza(r.excepcion))}</span>`;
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
    texto.textContent = 'Descargando el motor de C# (unos 10 MB, solo la primera vez)…';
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
