import { defineCollection } from 'astro:content';
import { glob } from 'astro/loaders';
import { z } from 'astro/zod';

const lecciones = defineCollection({
  loader: glob({ pattern: '**/*.mdx', base: './src/content/lecciones' }),
  schema: z.object({
    titulo: z.string(),
    /** slug de la línea en src/data/temario.ts */
    linea: z.enum(['lenguaje', 'por-dentro', 'historia']),
    /** slug de la sección dentro de la línea */
    seccion: z.string(),
    /** slug de la lección dentro de la sección («reto» para el reto) */
    tema: z.string(),
    minutos: z.number(),
    resumen: z.string(),
    /** Reto de la sección, no una lección */
    reto: z.boolean().default(false),
    /** Párrafo inicial (HTML simple) */
    intro: z.string(),
    /** Versión de C# o .NET que estrena lo que enseña la lección (insignia junto al título) */
    version: z.string().optional(),
  }),
});

export const collections = { lecciones };
