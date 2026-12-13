// Sitemap para los buscadores: la portada, las líneas, las páginas para el camino y cada lección y reto.
import type { APIRoute } from 'astro';
import { getCollection } from 'astro:content';
import { LINEAS, ruta } from '../data/temario';

export const GET: APIRoute = async ({ site }) => {
  const lecciones = await getCollection('lecciones');
  const rutas = ['/', ...LINEAS.map((l) => `/${l.slug}`), '/glosario', '/creditos', '/rayos', '/novedades', '/errores', '/que-puedo-construir',
    ...lecciones.map((x) => ruta(x.data.linea, x.data.seccion, x.data.tema))];
  const xml = `<?xml version="1.0" encoding="UTF-8"?>
<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">
${rutas.map((r) => `  <url><loc>${new URL(r, site).href}</loc></url>`).join('\n')}
</urlset>
`;
  return new Response(xml, { headers: { 'Content-Type': 'application/xml; charset=utf-8' } });
};
