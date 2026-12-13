// Compila el motor de C# (Roslyn + runtime de .NET en WebAssembly) y lo copia
// a public/compilador/ para que Astro lo sirva como archivos estáticos.
//
//   node herramientas/compilador.mjs
//
// Resultado:
//   public/compilador/_framework/   runtime de .NET, Roslyn y el motor (dotnet.js)
//   public/compilador/refs/         ensamblados de referencia contra los que
//                                   compila el código del alumno
//   public/compilador/refs.json     lista de esos ensamblados
import { execFileSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';

const raiz = new URL('..', import.meta.url).pathname.replace(/^\/([A-Za-z]:)/, '$1');
const proyecto = join(raiz, 'motor', 'Compilador');
const publicado = join(proyecto, 'bin', 'Release', 'net11.0', 'publish', 'wwwroot');
const destino = join(raiz, 'public', 'compilador');

// Lo que el alumno puede usar sin instalar nada. Agregar aquí si una lección lo necesita.
const REFERENCIAS = [
  'System.Runtime',
  'System.Console',
  'System.Collections',
  'System.Collections.Concurrent',
  'System.Linq',
  'System.Linq.Expressions',
  'System.Linq.Queryable',
  'System.Linq.Parallel',
  'Microsoft.CSharp',
  'System.Reflection.Primitives',
  'System.Reflection.Emit',
  'System.Reflection.Metadata',
  'System.Runtime.Loader',
  'System.Memory',
  'System.Runtime.Numerics',
  'System.Text.RegularExpressions',
  'System.Threading',
  'System.Threading.Tasks.Parallel',
  'System.Threading.Channels',
  'System.Threading.Thread',
  'System.Net.Http',
  'System.Net.Primitives',
  'System.ObjectModel',
  'System.Collections.Immutable',
  'System.Text.Json',
  'System.Text.Encoding.Extensions',
  'System.Runtime.Intrinsics',
  'System.Runtime.InteropServices',
];
// Los mismos «usings implícitos» que trae una aplicación de consola (están en motor/Compilador/Compilador.cs
// y en motor/Ejecutor/Program.cs): System, System.Collections.Generic, System.IO, System.Linq,
// System.Net.Http, System.Threading y System.Threading.Tasks.

rmSync(join(proyecto, 'bin', 'Release', 'net11.0', 'publish'), { recursive: true, force: true });
console.log('› dotnet publish');
execFileSync('dotnet', ['publish', proyecto, '-c', 'Release', '-nologo', '-v', 'quiet'], { stdio: 'inherit' });

// Ref pack de .NET 11 instalado con el SDK.
const dotnetRaiz = process.env.DOTNET_ROOT ?? (process.platform === 'win32' ? 'C:/Program Files/dotnet' : '/usr/share/dotnet');
const packs = join(dotnetRaiz, 'packs', 'Microsoft.NETCore.App.Ref');
const version = readdirSync(packs).filter((v) => v.startsWith('11.')).sort().at(-1);
if (!version) throw new Error(`No encontré el ref pack de .NET 11 en ${packs}`);
const refs = join(packs, version, 'ref', 'net11.0');

rmSync(destino, { recursive: true, force: true });
mkdirSync(join(destino, 'refs'), { recursive: true });
cpSync(join(publicado, '_framework'), join(destino, '_framework'), { recursive: true });
for (const nombre of REFERENCIAS) {
  const archivo = join(refs, `${nombre}.dll`);
  if (!existsSync(archivo)) throw new Error(`Falta ${archivo}`);
  // .bin y no .dll: algunos hosts bloquean o reescriben las descargas de .dll.
  cpSync(archivo, join(destino, 'refs', `${nombre}.bin`));
}
writeFileSync(join(destino, 'refs.json'), JSON.stringify(REFERENCIAS));
console.log(`✓ Motor copiado a public/compilador (ref pack ${version})`);
