// @ts-check
import { defineConfig } from 'astro/config';
import mdx from '@astrojs/mdx';
import { satteri } from '@astrojs/markdown-satteri';
import { inicioDePunto } from './src/lib/inicio-de-punto.mjs';
import { enlacesGlosario } from './src/lib/enlaces-glosario.mjs';
import { temaCodigo } from './src/lib/tema-codigo.mjs';

export default defineConfig({
  site: 'https://domina-csharp.pages.dev',
  integrations: [mdx()],
  markdown: {
    processor: satteri({ hastPlugins: [inicioDePunto, enlacesGlosario] }),
    shikiConfig: { theme: temaCodigo, langAlias: { cs: 'csharp', il: 'asm' } },
  },
  // Cada página se genera como archivo (lenguaje/fundamentos/texto.html): Cloudflare Pages la
  // sirve sin redirigir antes a la versión con barra final.
  build: { format: 'file' },
  trailingSlash: 'never',
  prefetch: { prefetchAll: true, defaultStrategy: 'hover' },
  vite: {
    worker: { format: 'es' },
    // El motor (.NET) y los ejemplos se compilan aparte: vigilar sus bin/obj solo traba al servidor.
    server: { watch: { ignored: ['**/motor/**', '**/dist/**', '**/docs/bocetos/**'] } },
  },
});
