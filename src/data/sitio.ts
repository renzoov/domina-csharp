// Direcciones del sitio y del repositorio, en un solo lugar.

export const SITIO = 'https://domina-csharp.pages.dev';
export const REPO = 'https://github.com/renzoov/domina-csharp';

/** Página para elegir qué tipo de problema reportar (los formularios están en .github/ISSUE_TEMPLATE/) */
export const REPORTAR = `${REPO}/issues/new/choose`;

/**
 * Abre el formulario «Error en una lección o ejercicio» con la página y el título ya completados.
 * GitHub completa los campos del formulario que se pasan por su id (aquí, «pagina»).
 */
export function reportarLeccion(ruta: string, titulo: string): string {
  const q = new URLSearchParams({
    template: '1-error-leccion.yml',
    title: `[Lección] ${titulo}: `,
    pagina: `${SITIO}${ruta}`,
  });
  return `${REPO}/issues/new?${q}`;
}

/** Lo mismo para un proyecto: el mismo formulario, con «[Proyecto]» en el título. */
export function reportarProyecto(ruta: string, titulo: string): string {
  const q = new URLSearchParams({
    template: '1-error-leccion.yml',
    title: `[Proyecto] ${titulo}: `,
    pagina: `${SITIO}${ruta}`,
  });
  return `${REPO}/issues/new?${q}`;
}

/** Páginas de apoyo del lateral («Para el camino»). Las que no existen todavía van como «pronto». */
interface Enlace { href: string; titulo: string; icono: string; /** Color del enlace (variable CSS) */ color: string; destacado?: boolean; /** Todavía no existe: se muestra «pronto» */ pronto?: boolean }

export const CAMINO: Enlace[] = [
  { href: '/rayos', color: 'var(--acento)', titulo: 'Rayos C#', icono: 'M4 6h16v12H4z M8 10l3 2-3 2 M13 14h3', destacado: true },
  { href: '/novedades', color: 'var(--l2)', titulo: 'Novedades por versión', icono: 'M12 3l2.5 5 5.5.8-4 3.9.9 5.5L12 15.6 7.1 18.2 8 12.7 4 8.8l5.5-.8z' },
  { href: '/errores', color: 'var(--mal)', titulo: 'Errores del compilador', icono: 'M12 3l9 16H3z M12 10v4 M12 17v.5' },
  { href: '/que-puedo-construir', color: 'var(--l3)', titulo: '¿Qué puedo construir?', icono: 'M3 21h18 M5 21V9l7-5 7 5v12 M10 21v-6h4v6' },
  { href: '/glosario', color: 'var(--ok)', titulo: 'Glosario', icono: 'M5 4h11a3 3 0 0 1 3 3v13H8a3 3 0 0 1-3-3z M5 17a3 3 0 0 1 3-3h11' },
  { href: '/progreso', color: 'var(--lila)', titulo: 'Mi progreso', icono: 'M4 20V10 M10 20V4 M16 20v-7 M22 20H2' },
];
