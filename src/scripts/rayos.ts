// Rayos C#: un editor libre con tres vistas del mismo código: la salida, el árbol de sintaxis que arma
// Roslyn y el IL que emite. Todo corre en el navegador, con el mismo motor que los ejemplos.
import { EditorSelection } from '@codemirror/state';
import { EditorView } from 'codemirror';
import { barraEstado, correr, crearEditor, obtenerMotor } from './editor';
import type { NodoSintaxis, ResultadoRayos } from './csharp';

const CLAVE = 'domina-csharp:rayos:v1';
const escapar = (s: string) => s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');

export function iniciarRayos(raiz: HTMLElement) {
  const inicial = JSON.parse(raiz.querySelector<HTMLScriptElement>('[data-inicial]')!.textContent!) as string;
  const cajaEditor = raiz.querySelector<HTMLElement>('[data-editor]')!;
  const salida = raiz.querySelector<HTMLElement>('[data-salida]')!;
  const vistaArbol = raiz.querySelector<HTMLElement>('[data-arbol]')!;
  const vistaIl = raiz.querySelector<HTMLElement>('[data-il]')!;
  const boton = raiz.querySelector<HTMLButtonElement>('[data-ejecutar]')!;
  const restaurar = raiz.querySelector<HTMLButtonElement>('[data-restaurar]')!;
  obtenerMotor();

  const estado = barraEstado();
  cajaEditor.after(estado);

  let guardado: string | null = null;
  try { guardado = localStorage.getItem(CLAVE); } catch { /* sin almacenamiento */ }
  const editor = crearEditor(cajaEditor, guardado ?? inicial, () => void ejecutar());
  editor.vista.dom.addEventListener('keyup', () => { try { localStorage.setItem(CLAVE, editor.codigo()); } catch { /* lleno */ } });

  restaurar.addEventListener('click', () => {
    editor.poner(inicial);
    try { localStorage.removeItem(CLAVE); } catch { /* nada */ }
  });

  // ----- Pestañas -----
  const pestanas = [...raiz.querySelectorAll<HTMLButtonElement>('[role="tab"]')];
  const elegir = (p: HTMLButtonElement) => {
    for (const x of pestanas) {
      const activa = x === p;
      x.setAttribute('aria-selected', String(activa));
      x.tabIndex = activa ? 0 : -1;
      document.getElementById(x.getAttribute('aria-controls')!)!.hidden = !activa;
    }
  };
  pestanas.forEach((p, i) => {
    p.addEventListener('click', () => elegir(p));
    p.addEventListener('keydown', (e) => {
      const d = e.key === 'ArrowRight' ? 1 : e.key === 'ArrowLeft' ? -1 : 0;
      if (!d) return;
      const sig = pestanas[(i + d + pestanas.length) % pestanas.length];
      elegir(sig);
      sig.focus();
    });
  });

  // ----- Ejecutar: salida, árbol e IL -----
  async function ejecutar() {
    boton.disabled = true;
    const codigo = editor.codigo();
    await correr(codigo, '', salida, estado);
    try {
      const r = await obtenerMotor().rayos(codigo);
      pintarArbol(r);
      pintarIl(r);
    } catch {
      vistaArbol.innerHTML = vistaIl.innerHTML = '<p class="vacio">El motor se reinició. Vuelve a ejecutar.</p>';
    }
    boton.disabled = false;
  }
  boton.addEventListener('click', () => void ejecutar());

  function pintarArbol(r: ResultadoRayos) {
    if (!r.arbol) { vistaArbol.innerHTML = '<p class="vacio">Sin árbol.</p>'; return; }
    const html = ['<ul class="arbol-raiz" role="tree">', nodoHtml(r.arbol, 0), '</ul>'];
    if (r.arbolRecortado) html.push('<p class="vacio">El árbol es muy grande: se muestran los primeros 4000 nodos.</p>');
    vistaArbol.innerHTML = html.join('');
  }

  function nodoHtml(n: NodoSintaxis, nivel: number): string {
    const pos = `data-l="${n.l}" data-c="${n.c}" data-lf="${n.lf}" data-cf="${n.cf}"`;
    if (n.t !== undefined) {
      const clase = /Keyword$/.test(n.k) ? 'tk-clave' : /Literal/.test(n.k) ? 'tk-literal' : /Identifier/.test(n.k) ? 'tk-id' : 'tk-otro';
      const texto = n.t.length > 40 ? n.t.slice(0, 40) + '…' : n.t;
      return `<li role="treeitem"><button type="button" class="token ${clase}" ${pos}><span class="k">${n.k}</span> <code>${escapar(texto)}</code></button></li>`;
    }
    const hijos = n.h ?? [];
    if (!hijos.length) return `<li role="treeitem"><button type="button" class="nodo" ${pos}>${n.k}</button></li>`;
    return `<li role="treeitem"><details${nivel < 6 ? ' open' : ''}><summary><button type="button" class="nodo" ${pos}>${n.k}</button></summary><ul role="group">${hijos.map((h) => nodoHtml(h, nivel + 1)).join('')}</ul></details></li>`;
  }

  // Al tocar un nodo, se marca en el editor el texto que abarca.
  vistaArbol.addEventListener('click', (e) => {
    const b = (e.target as HTMLElement).closest<HTMLElement>('[data-l]');
    if (!b) return;
    if (b.closest('summary')) e.preventDefault();
    const doc = editor.vista.state.doc;
    const off = (l: number, c: number) => {
      const linea = doc.line(Math.min(Math.max(l, 1), doc.lines));
      return Math.min(linea.from + c - 1, linea.to);
    };
    const desde = off(+b.dataset.l!, +b.dataset.c!);
    const hasta = off(+b.dataset.lf!, +b.dataset.cf!);
    editor.vista.dispatch({ selection: EditorSelection.single(desde, hasta), effects: EditorView.scrollIntoView(desde, { y: 'center' }) });
    vistaArbol.querySelector('.elegido')?.classList.remove('elegido');
    b.classList.add('elegido');
  });

  function pintarIl(r: ResultadoRayos) {
    if (!r.compilo || !r.il) {
      vistaIl.innerHTML = '<p class="vacio">El código no compila: no hay IL. Revisa la pestaña Salida.</p>';
      return;
    }
    vistaIl.innerHTML = `<pre class="il">${resaltarIl(r.il)}</pre>`;
  }

  // Primera vista: en cuanto el motor carga, se muestran los tres paneles del código inicial.
  void obtenerMotor().esperarListo().then(() => ejecutar());
}

function resaltarIl(il: string): string {
  return il.split('\n').map((linea) => {
    const e = escapar(linea);
    const m = /^(\s*)(IL_[0-9A-F]{4}):( )([a-z][a-z0-9.]*)(.*)$/.exec(e);
    if (m) {
      const resto = m[5].replace(/(&quot;|")(.*)\1$/, '<span class="il-str">$&</span>').replace(/\bIL_[0-9A-F]{4}\b/g, '<span class="il-et">$&</span>');
      return `${m[1]}<span class="il-et">${m[2]}</span>:${m[3]}<span class="il-op">${m[4]}</span>${resto}`;
    }
    if (/^\s*\/\//.test(e)) return `<span class="il-com">${e}</span>`;
    return e.replace(/^(\s*)(\.[a-z]+)/, '$1<span class="il-dir">$2</span>').replace(/\b(try|catch|finally|filter|fault|extends|implements)\b/g, '<span class="il-dir">$1</span>');
  }).join('\n');
}
