// Marca con la clase «inicio» la negrita con la que empieza un punto de una lista
// («**Antes de salir.** Tu navegador…»), para pintarla distinta de las palabras clave del medio.
// Solo cuenta si no hay texto antes; los espacios en blanco no cuentan.
// Es un plugin de hast para Sätteri, el procesador de Markdown de Astro 7.
const primerHijo = (nodo) => nodo.children?.find((h) => !(h.type === 'text' && !h.value.trim()));

export const inicioDePunto = {
  name: 'inicio-de-punto',
  element: {
    filter: ['li'],
    visit(nodo, ctx) {
      let primero = primerHijo(nodo);
      // En las listas «sueltas», el contenido del punto va dentro de un <p>
      if (primero?.type === 'element' && primero.tagName === 'p') primero = primerHijo(primero);
      if (primero?.type === 'element' && primero.tagName === 'strong') ctx.setProperty(primero, 'className', ['inicio']);
    },
  },
};
