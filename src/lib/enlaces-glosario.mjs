// Enlaza al glosario la primera aparición de cada término en cada lección (docs/decisiones.md:
// «la primera aparición en las lecciones enlaza a su definición»). Es un plugin de hast para Sätteri.
// Reglas:
// - Solo en las lecciones (src/content/lecciones), solo en el texto propio de la lección: nunca dentro
//   de títulos, enlaces, código, ni dentro de componentes (recuadros, ilustraciones, ejercicios).
// - Una vez por término y por lección, y nunca en la lección que ese término ya enlaza en el glosario.
// - Las siglas (dos mayúsculas o más) distinguen mayúsculas; las palabras aceptan la inicial en
//   mayúscula o minúscula. Se aceptan plurales en -s y -es.
// - Algunos términos son palabras demasiado comunes para enlazarlas solas (EXCLUIDOS).
import { GLOSARIO } from '../data/glosario.ts';
import { aSlug } from '../data/temario.ts';

const EXCLUIDOS = new Set([
  // Palabras demasiado comunes en el texto para enlazarlas cada vez
  // o que en español también significan otra cosa (una «solución» a un problema, un «proceso» cualquiera)
  'Variable', 'Tipo', 'Literal', 'Compilador', 'Diagnóstico', 'Solución', 'Proyecto', 'Registro', 'Raíz',
  'Proceso', 'Generación', 'Parámetro', 'Host', 'Runtime',
]);
const NO_ENTRAR = new Set(['a', 'code', 'pre', 'kbd', 'figure', 'h1', 'h2', 'h3', 'h4', 'h5', 'h6', 'svg', 'button', 'summary', 'figcaption', 'script', 'style']);

const escapar = (s) => s.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
const esSigla = (s) => (s.match(/[A-Z]/g) ?? []).length >= 2;

// Cada término puede tener varias formas: «HPACK y QPACK», «DoH, DoT y DoQ», «Cache hit / miss»
const formas = [];
for (const g of GLOSARIO) {
  if (EXCLUIDOS.has(g.t)) continue;
  const partes = /^[A-Za-z0-9-]+(, [A-Za-z0-9-]+)*( y [A-Za-z0-9-]+)$/.test(g.t) && g.t.split(/, | y /).every(esSigla)
    ? g.t.split(/, | y /)
    : [g.t];
  for (const p of partes) formas.push({ texto: p, slug: aSlug(g.t), ruta: g.ruta, def: g.def });
}
formas.sort((a, b) => b.texto.length - a.texto.length);
const patron = (f) => {
  const cuerpo = escapar(f.texto);
  if (esSigla(f.texto)) return cuerpo;
  const i = f.texto.charAt(0);
  return `[${i.toUpperCase()}${i.toLowerCase()}]${escapar(f.texto.slice(1))}`;
};
const RE = new RegExp(`(?<![\\p{L}\\p{N}_/#.-])(?:${formas.map((f) => `(${patron(f)}(?:es|s)?)`).join('|')})(?![\\p{L}\\p{N}_])`, 'gu');

export const enlacesGlosario = {
  name: 'enlaces-glosario',
  text(nodo, ctx) {
    const archivo = ctx.fileURL ? decodeURIComponent(ctx.fileURL.pathname) : '';
    const m = archivo.match(/\/content\/lecciones\/(.+)\.mdx?$/);
    if (!m || !nodo.value.trim()) return;
    const aqui = `/${m[1]}`;
    // ¿Está dentro de algo donde no se enlaza?
    for (let p = ctx.parent(nodo); p; p = ctx.parent(p)) {
      if (p.type === 'mdxJsxFlowElement' || p.type === 'mdxJsxTextElement') return;
      if (p.type === 'element' && NO_ENTRAR.has(p.tagName)) return;
    }
    const usados = (ctx.data.glosados ??= new Set());
    const piezas = [];
    let desde = 0;
    for (const r of nodo.value.matchAll(RE)) {
      const k = r.slice(1).findIndex((x) => x !== undefined);
      const f = formas[k];
      if (usados.has(f.slug) || f.ruta === aqui) continue;
      usados.add(f.slug);
      if (r.index > desde) piezas.push({ type: 'text', value: nodo.value.slice(desde, r.index) });
      piezas.push({
        type: 'element', tagName: 'a',
        properties: { href: `/glosario#${f.slug}`, className: ['glosa'], title: f.def },
        children: [{ type: 'text', value: r[0] }],
      });
      desde = r.index + r[0].length;
    }
    if (!piezas.length) return;
    if (desde < nodo.value.length) piezas.push({ type: 'text', value: nodo.value.slice(desde) });
    ctx.replaceNode(nodo, piezas);
  },
};
