// Tema de colores del código hecho con variables CSS (src/styles/global.css): el mismo HTML se
// pinta bien en modo oscuro y en modo claro, y combina con la paleta del sitio.
/** @type {import("shiki").ThemeRegistration} */
export const temaCodigo = {
  name: 'domina-csharp',
  type: 'dark',
  colors: { 'editor.background': 'var(--codigo-fondo)', 'editor.foreground': 'var(--texto)' },
  tokenColors: [
    { scope: ['comment', 'punctuation.definition.comment'], settings: { foreground: 'var(--c)', fontStyle: 'italic' } },
    { scope: ['keyword', 'storage', 'storage.type', 'storage.modifier', 'keyword.type', 'constant.language', 'variable.language', 'keyword.operator.new', 'keyword.operator.expression'], settings: { foreground: 'var(--k)' } },
    { scope: ['string', 'string.quoted', 'punctuation.definition.string', 'string.interpolated', 'constant.character'], settings: { foreground: 'var(--s)' } },
    { scope: ['punctuation.definition.interpolation', 'punctuation.section.interpolation'], settings: { foreground: 'var(--k)' } },
    { scope: ['constant.numeric'], settings: { foreground: 'var(--n)' } },
    { scope: ['entity.name.type', 'entity.name.type.class', 'entity.name.type.struct', 'entity.name.type.interface', 'entity.name.type.enum', 'support.type', 'entity.name.type.namespace', 'support.class'], settings: { foreground: 'var(--t)' } },
    { scope: ['entity.name.function', 'support.function'], settings: { foreground: 'var(--m)' } },
    { scope: ['keyword.operator', 'punctuation'], settings: { foreground: 'var(--texto-2)' } },
    { scope: ['variable.parameter', 'entity.name.variable.parameter'], settings: { foreground: 'var(--texto)' } },
  ],
};

